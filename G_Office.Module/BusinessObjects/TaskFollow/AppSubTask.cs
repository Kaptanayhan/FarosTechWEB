using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using System;
using System.ComponentModel;

namespace G_Office.Core
{
    [DefaultClassOptions]
    [XafDisplayName("Alt Görev (Checklist)")]
    [DefaultProperty(nameof(Title))]
    public class AppSubTask : CoreEntity
    {
        public AppSubTask(Session session) : base(session) { }

        protected override string GetPrefix() => "SUB";

        private AppTask _mainTask;
        [Association("AppTask-AppSubTasks")]
        [XafDisplayName("Ana İş")]
        [Browsable(false)]
        public AppTask MainTask
        {
            get => _mainTask;
            set => SetPropertyValue(nameof(MainTask), ref _mainTask, value);
        }

        private string _title;
        [XafDisplayName("Görev Adımı / Yapılacak İş")]
        [RuleRequiredField]
        [Size(250)]
        public string Title
        {
            get => _title;
            set => SetPropertyValue(nameof(Title), ref _title, value);
        }

        private bool _isCompleted;
        [ImmediatePostData] // Tıklandığı an sunucuya bildirir
        [XafDisplayName("Tamamlandı mı?")]
        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                bool oldValue = _isCompleted;
                if (SetPropertyValue(nameof(IsCompleted), ref _isCompleted, value))
                {
                    if (!IsLoading && !IsSaving && oldValue != value)
                    {
                        CompletedDate = value ? DateTime.Now : null;

                        // Saf XPO Tetiklemesi: Ana nesnedeki SetPropertyValue'yu çalıştırır
                        MainTask?.UpdateCompletionRate();
                    }
                }
            }
        }

        private DateTime? _completedDate;
        [XafDisplayName("Tamamlanma Tarihi")]
        [ModelDefault("AllowEdit", "False")]
        public DateTime? CompletedDate
        {
            get => _completedDate;
            set => SetPropertyValue(nameof(CompletedDate), ref _completedDate, value);
        }
    }
}