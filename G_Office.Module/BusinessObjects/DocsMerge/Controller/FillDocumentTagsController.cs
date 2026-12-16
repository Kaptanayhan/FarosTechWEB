using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using G_Office.Core.DocsMerge;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;

namespace G_Office.Core.DocsMerge.Controllers;

public class FillDocumentTagsController : ObjectViewController<DetailView, DocumentTemplate>
{
    private SimpleAction _fillTagsAction;

    public FillDocumentTagsController()
    {
        _fillTagsAction = new SimpleAction(this, "FillTagsFromGoogleDoc", PredefinedCategory.View)
        {
            Caption = "1. Şablondaki Tag'leri Doldur (Fill)",
            ImageName = "Action_Refresh",
            ToolTip = "Google Doc içerisindeki {{...}} etiketlerini tarar ve eşleşme tablosuna ekler."
        };
        _fillTagsAction.Execute += FillTagsAction_Execute;
    }

    private async void FillTagsAction_Execute(object sender, SimpleActionExecuteEventArgs e)
    {
        var template = ViewCurrentObject;
        if (template == null || string.IsNullOrEmpty(template.GoogleDocId))
        {
            throw new UserFriendlyException("Lütfen önce bir Google Drive Şablon dosyası seçiniz.");
        }

        try
        {
            // GoogleDriveService DI konteynerinden çekildiğinde ITenantContextService'i otomatik alır
            var driveService = Application.ServiceProvider.GetRequiredService<GoogleDriveService>();

            List<string> placeholders = await driveService.GetDocumentPlaceholdersAsync(template.GoogleDocId);

            if (placeholders == null || !placeholders.Any())
            {
                Application.ShowViewStrategy.ShowMessage("Şablon içinde hiçbir {{Tag}} bulunamadı.", InformationType.Warning);
                return;
            }

            int addedCount = 0;
            foreach (var tag in placeholders)
            {
                bool exists = template.Mappings.Any(m => m.PlaceholderName == tag);
                if (!exists)
                {
                    var newMap = ObjectSpace.CreateObject<DocumentFieldMap>();
                    newMap.Template = template;
                    newMap.PlaceholderName = tag;
                    template.Mappings.Add(newMap);
                    addedCount++;
                }
            }

            View.Refresh();
            Application.ShowViewStrategy.ShowMessage($"{addedCount} yeni etiket tabloya eklendi!", InformationType.Success);
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException($"Tag'ler çekilirken hata oluştu: {ex.Message}");
        }
    }
}