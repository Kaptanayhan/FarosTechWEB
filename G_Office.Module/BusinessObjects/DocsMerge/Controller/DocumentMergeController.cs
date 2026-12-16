using System;
using System.Linq;
using System.Threading.Tasks;
using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Editors;
using DevExpress.Persistent.Base;
using G_Office.Core.DocsMerge.Services;
using G_Office.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace G_Office.Core.DocsMerge.Controllers;

public class DocumentMergeController : ObjectViewController<DetailView, DocumentTemplate>
{
    private PopupWindowShowAction _generateDocumentAction;

    public DocumentMergeController()
    {
        _generateDocumentAction = new PopupWindowShowAction(this, "GenerateDocumentFromTemplateAction", PredefinedCategory.View)
        {
            Caption = "2. Doküman Oluştur / Birleştir",
            ImageName = "Action_Export_ToDocx",
            ToolTip = "Şablonu seçilen veri kaydıyla birleştirerek Google Drive üzerinde yeni doküman üretir.",
            SelectionDependencyType = SelectionDependencyType.RequireSingleObject
        };

        _generateDocumentAction.CustomizePopupWindowParams += GenerateDocumentAction_CustomizePopupWindowParams;
        _generateDocumentAction.Execute += GenerateDocumentAction_Execute;
    }

    private void GenerateDocumentAction_CustomizePopupWindowParams(object sender, CustomizePopupWindowParamsEventArgs e)
    {
        var template = ViewCurrentObject;
        if (template == null || template.TargetType == null)
        {
            throw new UserFriendlyException("Lütfen önce bir Hedef Modül / BO seçiniz.");
        }

        if (string.IsNullOrEmpty(template.GoogleDocId))
        {
            throw new UserFriendlyException("Lütfen bir Google Drive Şablon dosyası seçiniz.");
        }

        if (!template.Mappings.Any())
        {
            throw new UserFriendlyException("Şablon için henüz alan eşleşmesi (Mapping) yapılmamış.");
        }

        // TargetType nesnesine ait kayıtları listelemek için popup ListView oluşturulur
        IObjectSpace targetOS = Application.CreateObjectSpace(template.TargetType);
        CollectionSourceBase collectionSource = Application.CreateCollectionSource(targetOS, template.TargetType, e.Action.Id);

        ListView listView = Application.CreateListView(
            Application.FindListViewId(template.TargetType),
            collectionSource,
            true
        );

        listView.Caption = $"Doküman Üretilecek Veri Kaydını Seçiniz ({template.SelectedType?.DisplayName})";
        e.View = listView;
    }

    private void GenerateDocumentAction_Execute(object sender, PopupWindowShowActionExecuteEventArgs e)
    {
        var template = ViewCurrentObject;
        var selectedTargetObject = e.PopupWindowViewCurrentObject;

        if (template == null || selectedTargetObject == null) return;

        try
        {
            var driveService = Application.ServiceProvider.GetRequiredService<GoogleDriveService>();

            // Varsa EntitySetting üzerinden varsayılan Google Drive klasör ID'sini al
            string targetFolderId = driveService.RootFolderId;
            var setting = ObjectSpace.FindObject<EntitySetting>(
                CriteriaOperator.Parse("TargetType = ?", template.TargetType));

            if (setting?.DefaultGoogleFolder != null && !string.IsNullOrEmpty(setting.DefaultGoogleFolder.GoogleDriveFolderId))
            {
                targetFolderId = setting.DefaultGoogleFolder.GoogleDriveFolderId;
            }

            // Doküman üretme işlemi
            string generatedDocUrl = Task.Run(async () =>
                await DocumentMergeEngine.GenerateDocumentAsync(
                    ObjectSpace,
                    template,
                    selectedTargetObject,
                    driveService,
                    targetFolderId
                )
            ).GetAwaiter().GetResult();

            Application.ShowViewStrategy.ShowMessage(
                $"Doküman başarıyla oluşturuldu! Bağlantı: {generatedDocUrl}",
                InformationType.Success,
                8000
            );
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException($"Doküman oluşturma hatası: {ex.Message}");
        }
    }
}