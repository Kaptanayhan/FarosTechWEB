using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;

namespace G_Office.Core.Controllers;

public class EntitySettingMapperController : ObjectViewController<DetailView, EntitySetting>
{
    private readonly PopupWindowShowAction _mapRazorComponentAction;

    public EntitySettingMapperController()
    {
        _mapRazorComponentAction = new PopupWindowShowAction(this, "MapRazorComponentAction", PredefinedCategory.Edit)
        {
            Caption = "Razor Bileşeni Eşleştir",
            ToolTip = "Bu nesneye bağlanacak özel Blazor/Razor bileşenini seçiniz.",
            ImageName = "Action_Grant",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };

        _mapRazorComponentAction.CustomizePopupWindowParams += MapRazorComponentAction_CustomizePopupWindowParams;
        _mapRazorComponentAction.Execute += MapRazorComponentAction_Execute;
    }

    private void MapRazorComponentAction_CustomizePopupWindowParams(object sender, CustomizePopupWindowParamsEventArgs e)
    {
        IObjectSpace os = Application.CreateObjectSpace(typeof(RazorComponentSelection));

        var availableComponents = new[]
        {
            new RazorComponentSelection
            {
                ComponentName = "GoogleDriveFileManager",
                DisplayName = "Google Drive Dosya Yöneticisi",
                Description = "Google Drive klasör içeriğini, dosya listesini ve önizleme panelini render eder.",
                Category = "Doküman Yönetimi"
            },
            new RazorComponentSelection
            {
                ComponentName = "DynamicDashboardViewer",
                DisplayName = "Görsel Metrik & Dashboard Paneli",
                Description = "İlgili entity için görsel grafikler, özet istatistikler ve kartlar sunar.",
                Category = "Raporlama"
            },
            new RazorComponentSelection
            {
                ComponentName = "CustomKanbanContainer",
                DisplayName = "Sürükle-Bırak İş Takip (Kanban) Kartları",
                Description = "Süreç adımlarını görsel kartlar halinde dinamik yönetmeyi sağlar.",
                Category = "İş Takibi"
            }
        };

        CollectionSourceBase collectionSource = Application.CreateCollectionSource(os, typeof(RazorComponentSelection), e.Action.Id);
        foreach (var comp in availableComponents)
        {
            collectionSource.Add(comp);
        }

        ListView listView = Application.CreateListView(
            Application.FindListViewId(typeof(RazorComponentSelection)),
            collectionSource,
            true
        );

        listView.Caption = "Kullanılabilir Dinamik İçerik Bileşenleri";
        e.View = listView;
    }

    private void MapRazorComponentAction_Execute(object sender, PopupWindowShowActionExecuteEventArgs e)
    {
        var selectedComponent = e.PopupWindowViewCurrentObject as RazorComponentSelection;
        if (selectedComponent != null && ViewCurrentObject != null)
        {
            ViewCurrentObject.MappedRazorComponent = selectedComponent.ComponentName;
            ObjectSpace.SetModified(ViewCurrentObject);

            Application.ShowViewStrategy.ShowMessage(
                $"'{selectedComponent.DisplayName}' bileşeni başarıyla eşleştirildi!",
                InformationType.Success
            );
        }
    }
}