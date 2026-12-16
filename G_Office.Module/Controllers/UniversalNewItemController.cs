using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Blazor.SystemModule;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.SystemModule;
using G_Office.Core.Attributes;
using System.Reflection;

namespace G_Office.Module.Controllers;

public class UniversalNewItemController : ViewController<ListView>
{
    private NewObjectViewController _newObjectController;
    private ListViewProcessCurrentObjectController _processRowController;

    protected override void OnActivated()
    {
        base.OnActivated();

        if (View.ObjectTypeInfo == null) return;

        var attr = View.ObjectTypeInfo.Type.GetCustomAttribute<NewItemBehaviorAttribute>();
        if (attr == null) return;

        _newObjectController = Frame.GetController<NewObjectViewController>();
        _processRowController = Frame.GetController<ListViewProcessCurrentObjectController>();

        // 🌟 Üstteki "+ New" butonuna basıldığında başka sekmeye gitmesin, POPUP açsın
        if (_newObjectController != null)
        {
            _newObjectController.NewObjectAction.Execute += NewObjectAction_Execute;
        }

        // 🌟 Satıra çift tıklandığında başka sekmeye gitmesin, POPUP açsın
        if (_processRowController != null)
        {
            _processRowController.CustomProcessSelectedItem += ProcessRowController_CustomProcessSelectedItem;
        }

        // Inline Mod için Grid ayarlarını yapıyoruz
        if (attr.Mode == NewItemMode.Inline)
        {
            ConfigureInlineMode();
        }
    }

    private void ConfigureInlineMode()
    {
        View.AllowEdit["UniversalInline"] = true;

        if (View.Model is IModelListView modelListView)
            modelListView.AllowEdit = true;

        if (View.Model is IModelListViewBlazor blazorListView)
            blazorListView.InlineEditMode = InlineEditMode.Batch;

        if (View.Model is IModelListViewNewItemRow newItemRowListView)
            newItemRowListView.NewItemRowPosition = NewItemRowPosition.Top;
    }

    private void NewObjectAction_Execute(object sender, SingleChoiceActionExecuteEventArgs e)
    {
        // Tam sayfa/sekme açmak yerine şık bir Modal Popup pencere açar
        e.ShowViewParameters.TargetWindow = TargetWindow.NewModalWindow;
    }

    private void ProcessRowController_CustomProcessSelectedItem(object sender, CustomProcessListViewSelectedItemEventArgs e)
    {
        // Detay açarken tam sekme açmak yerine Modal Popup pencere açar
        e.InnerArgs.ShowViewParameters.TargetWindow = TargetWindow.NewModalWindow;
    }

    protected override void OnDeactivated()
    {
        if (_newObjectController != null)
        {
            _newObjectController.NewObjectAction.Execute -= NewObjectAction_Execute;
        }

        if (_processRowController != null)
        {
            _processRowController.CustomProcessSelectedItem -= ProcessRowController_CustomProcessSelectedItem;
        }

        base.OnDeactivated();
    }
}