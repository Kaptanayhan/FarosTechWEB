using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor;
using DevExpress.ExpressApp.Blazor.Components;
using DevExpress.ExpressApp.Blazor.Components.Models;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Templates;
using DevExpress.Xpo;
using G_Office.Blazor.Server.Editors.KANBAN;
using G_Office.Core;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace G_Office.Blazor.Server.Editors
{
    /// <summary>
    /// G_Office.Core.AppTask XPO modeline özel, XAF ListView'leri interaktif 
    /// Kanban Board panosuna dönüştüren ListEditor.
    /// Model Editör'den (Model.xafml) AppTask_ListView seçilerek:
    /// EditorType = typeof(KanbanListEditor) yapıldığında devreye girer.
    /// </summary>
    [ListEditor(typeof(AppTask), false)]
    public class KanbanListEditor : ListEditor, IComplexListEditor, IComponentContentHolder
    {
        // CollectionSource bir tip olduğu için instance alanı olarak tanımlıyoruz:
        private CollectionSourceBase _collectionSource;
        private IObjectSpace _objectSpace;
        private XafApplication _application;
        private readonly List<object> _selectedObjects = new();

        public KanbanListEditor(IModelListView model) : base(model) { }

        public RenderFragment ComponentContent => builder =>
        {
            if (Control == null)
            {
                CreateControls();
            }
            builder.OpenComponent<XafKanbanBoardView>(0);
            builder.AddAttribute(1, nameof(XafKanbanBoardView.ComponentModel), Control as KanbanListEditorModel);
            builder.CloseComponent();
        };

        public override SelectionType SelectionType => SelectionType.FocusedObject;

        public override IList GetSelectedObjects() => _selectedObjects.AsReadOnly();

        public IList SelectedObjects => GetSelectedObjects();

        public override IContextMenuTemplate ContextMenuTemplate => null;

        protected override object CreateControlsCore()
        {
            var model = new KanbanListEditorModel(this);
            if (DataSource != null)
            {
                model.Tasks = DataSource as IEnumerable;
            }
            return model;
        }

        protected override void AssignDataSourceToControl(object dataSource)
        {
            if (Control is KanbanListEditorModel model)
            {
                model.Tasks = dataSource as IEnumerable;
                model.Refresh();
            }
        }

        public override void Refresh()
        {
            if (Control is KanbanListEditorModel model)
            {
                // _collectionSource nesne referansı üzerinden güvenli erişim:
                if (_collectionSource?.Collection != null)
                {
                    model.Tasks = _collectionSource.Collection as IEnumerable;
                }
                model.Refresh();
            }
        }

        public void Setup(CollectionSourceBase collectionSource, XafApplication application)
        {
            _collectionSource = collectionSource;
            _objectSpace = collectionSource?.ObjectSpace;
            _application = application;

            if (collectionSource != null)
            {
                collectionSource.CollectionReloaded += (s, e) => Refresh();
                collectionSource.CriteriaApplied += (s, e) => Refresh();
            }
        }

        /// <summary>
        /// Sürükle-bırak veya durum değişikliğini canlı ObjectSpace üzerinden GUID ile güvenle uygular.
        /// ObjectDisposedException hatasını %100 önler.
        /// </summary>
        public void UpdateTaskStatusById(Guid taskId, AppTaskStatus newStatus)
        {
            if (taskId == Guid.Empty || _objectSpace == null) return;

            var task = _objectSpace.GetObjectByKey<AppTask>(taskId);
            if (task == null) return;

            if (task.Status == newStatus) return;

            task.Status = newStatus;

            // Eğer Tamamlandı aşamasına çekildiyse ve alt görevler varsa, alt görevleri tamamla
            if (newStatus == AppTaskStatus.Completed && task.SubTasks != null)
            {
                foreach (AppSubTask sub in task.SubTasks)
                {
                    if (!sub.IsCompleted)
                    {
                        sub.IsCompleted = true;
                        sub.CompletedDate = DateTime.Now;
                    }
                }
                task.UpdateCompletionRate();
            }

            _objectSpace.SetModified(task);
            _objectSpace.CommitChanges();
            Refresh();
        }

        public void UpdateTaskStatus(AppTask task, AppTaskStatus newStatus)
        {
            if (task == null || _objectSpace == null) return;

            Guid taskId = Guid.Empty;
            try
            {
                taskId = (Guid)_objectSpace.GetKeyValue(task);
            }
            catch (ObjectDisposedException)
            {
                Refresh();
                return;
            }

            UpdateTaskStatusById(taskId, newStatus);
        }

        /// <summary>
        /// Alt görev checklist kutusu tıklandığında canlı ObjectSpace üzerinden taze nesne alır.
        /// Eski lambda kapanımlarındaki disposed nesnelere erişimi engeller.
        /// </summary>
        public void ToggleSubTaskById(Guid taskId, Guid subTaskId)
        {
            if (subTaskId == Guid.Empty || _objectSpace == null) return;

            var currentSub = _objectSpace.GetObjectByKey<AppSubTask>(subTaskId);
            if (currentSub == null) return;

            var currentTask = taskId != Guid.Empty ? _objectSpace.GetObjectByKey<AppTask>(taskId) : null;

            currentSub.IsCompleted = !currentSub.IsCompleted;
            currentSub.CompletedDate = currentSub.IsCompleted ? DateTime.Now : null;

            if (currentTask != null)
            {
                currentTask.UpdateCompletionRate();
                _objectSpace.SetModified(currentTask);
            }

            _objectSpace.SetModified(currentSub);
            _objectSpace.CommitChanges();
            Refresh();
        }

        public void ToggleSubTask(AppTask task, AppSubTask subTask)
        {
            if (task == null || subTask == null || _objectSpace == null) return;

            Guid taskId = Guid.Empty;
            Guid subTaskId = Guid.Empty;
            try
            {
                taskId = (Guid)_objectSpace.GetKeyValue(task);
                subTaskId = (Guid)_objectSpace.GetKeyValue(subTask);
            }
            catch (ObjectDisposedException)
            {
                Refresh();
                return;
            }

            ToggleSubTaskById(taskId, subTaskId);
        }

        public void OpenTaskDetailView(AppTask task)
        {
            if (task == null || _application == null) return;

            Guid taskId = Guid.Empty;
            try
            {
                taskId = (Guid)_objectSpace.GetKeyValue(task);
            }
            catch (ObjectDisposedException)
            {
                Refresh();
                return;
            }

            OpenTaskDetailViewById(taskId);
        }

        public void OpenTaskDetailViewById(Guid taskId)
        {
            if (taskId == Guid.Empty || _application == null) return;

            // 1. Yeni, bağımsız bir ObjectSpace oluştur (Hata 1096'yı önler)
            IObjectSpace newObjectSpace = _application.CreateObjectSpace(typeof(AppTask));

            // 2. Nesneyi yeni context'e yükle
            var taskInNewSpace = newObjectSpace.GetObjectByKey<AppTask>(taskId);
            if (taskInNewSpace == null)
            {
                newObjectSpace.Dispose();
                return;
            }

            // 3. Yeni ObjectSpace ile Root DetailView oluştur
            DetailView detailView = _application.CreateDetailView(newObjectSpace, taskInNewSpace, isRoot: true);

            // 4. Detay penceresi kapandığında listeyi tazele
            detailView.Closed += (s, e) =>
            {
                try
                {
                    _objectSpace?.Refresh();
                }
                catch { }

                _collectionSource?.Reload();
                Refresh();
            };

            // 5. Popup modal pencere olarak aç
            ShowViewParameters svp = new ShowViewParameters(detailView)
            {
                TargetWindow = TargetWindow.NewModalWindow,
                Context = TemplateContext.View
            };
            _application.ShowViewStrategy.ShowView(svp, new ShowViewSource(null, null));
        }
    }

    public class KanbanListEditorModel : ComponentModelBase
    {
        public KanbanListEditor Editor { get; }

        public IEnumerable Tasks
        {
            get => GetPropertyValue<IEnumerable>();
            set => SetPropertyValue(value);
        }

        public KanbanListEditorModel(KanbanListEditor editor)
        {
            Editor = editor;
        }

        public void Refresh() => Tasks = Tasks;

        public override Type ComponentType => typeof(XafKanbanBoardView);
    }
}