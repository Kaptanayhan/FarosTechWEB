using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Xpo;
using G_Office.Core.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace G_Office.Core.DocsMerge.Services;

public static class DocumentMergeEngine
{
    public static async Task<string> GenerateDocumentAsync(
        IObjectSpace objectSpace,
        DocumentTemplate template,
        object targetBOInstance,
        GoogleDriveService driveService,
        string targetFolderId)
    {
        if (template == null || targetBOInstance == null || string.IsNullOrEmpty(template.GoogleDocId))
            throw new ArgumentNullException("Şablon veya Hedef BO boş olamaz.");

        // 1. XPO Verilerini Ana Thread Üzerinde Hızlıca Topla
        var textValues = new Dictionary<string, string>();
        var imageValues = new Dictionary<string, byte[]>();

        foreach (var map in template.Mappings)
        {
            if (string.IsNullOrEmpty(map.PlaceholderName) || string.IsNullOrEmpty(map.XpoMemberPath))
                continue;

            try
            {
                CriteriaOperator criteria = CriteriaOperator.Parse(map.XpoMemberPath);
                var evaluator = ((XPObjectSpace)objectSpace).GetExpressionEvaluator(template.TargetType, criteria);
                object evaluatedValue = evaluator.Evaluate(targetBOInstance);

                if (map.MapType == MappingType.Image && evaluatedValue is byte[] imageBytes)
                {
                    imageValues[map.PlaceholderName] = imageBytes;
                }
                else
                {
                    textValues[map.PlaceholderName] = evaluatedValue?.ToString() ?? string.Empty;
                }
            }
            catch
            {
                textValues[map.PlaceholderName] = string.Empty;
            }
        }

        // 2. Kopyalama + Değiştirme (Minimum HTTP İsteği ile)
        string newDocName = $"{template.TemplateName}_{DateTime.Now:yyyyMMdd_HHmm}";
        string newFileId = await driveService.CopyFileAsync(template.GoogleDocId, newDocName, targetFolderId).ConfigureAwait(false);

        // Metin etiketlerini tek bir BatchUpdate ile bas
        if (textValues.Count > 0)
        {
            await driveService.MergeTextFieldsAsync(newFileId, textValues).ConfigureAwait(false);
        }

        // Resim etiketleri varsa işle
        foreach (var imgKv in imageValues)
        {
            await driveService.MergeImageFieldsAsync(newFileId, imgKv.Key, imgKv.Value, targetFolderId).ConfigureAwait(false);
        }

        return $"https://docs.google.com/document/d/{newFileId}/edit";
    }
}