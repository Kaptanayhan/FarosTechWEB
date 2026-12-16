using System;
using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Templates;
using DevExpress.Persistent.Base;

namespace G_Office.Core.Controllers;

public class EntitySettingShortcutController : ViewController
{
    private SimpleAction _openEntitySettingAction;

    public EntitySettingShortcutController()
    {
        TargetViewType = ViewType.DetailView;

        _openEntitySettingAction = new SimpleAction(this, "OpenEntitySettingAction", PredefinedCategory.Export)
        {
            SelectionDependencyType = SelectionDependencyType.Independent,
            PaintStyle = ActionItemPaintStyle.Image,
            ImageName = "Action_Edit"
        };

        _openEntitySettingAction.Execute += OpenEntitySettingAction_Execute;
    }

    protected override void OnActivated()
    {
        base.OnActivated();

        bool hasSettingAttr = View.ObjectTypeInfo?.Type != null &&
                              Attribute.IsDefined(View.ObjectTypeInfo.Type, typeof(HasSettingAttribute));

        _openEntitySettingAction.Active["HasSettingCheck"] = hasSettingAttr;
    }

    private void OpenEntitySettingAction_Execute(object sender, SimpleActionExecuteEventArgs e)
    {
        Type currentObjectType = View.ObjectTypeInfo.Type;
        IObjectSpace os = Application.CreateObjectSpace(typeof(EntitySetting));

        EntitySetting setting = os.FindObject<EntitySetting>(
            CriteriaOperator.Parse("TargetType = ?", currentObjectType))
            ?? os.CreateObject<EntitySetting>();

        if (os.IsNewObject(setting))
        {
            setting.TargetType = currentObjectType;
        }

        DetailView detailView = Application.CreateDetailView(os, setting);
        detailView.ViewEditMode = DevExpress.ExpressApp.Editors.ViewEditMode.Edit;

        e.ShowViewParameters.CreatedView = detailView;
        e.ShowViewParameters.TargetWindow = TargetWindow.NewModalWindow;
        e.ShowViewParameters.Context = TemplateContext.PopupWindow;
    }
}