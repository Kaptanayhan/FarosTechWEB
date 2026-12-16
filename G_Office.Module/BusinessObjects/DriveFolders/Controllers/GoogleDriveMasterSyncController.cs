using System;
using System.Linq;
using System.Threading.Tasks;
using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using G_Office.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace G_Office.Core.DocsMerge.Controllers;

public class GoogleDriveMasterSyncController : ObjectViewController<ListView, DriveTemplatesFiles>
{
    private SimpleAction _syncSnapshotAction;

    public GoogleDriveMasterSyncController()
    {
        _syncSnapshotAction = new SimpleAction(this, "SyncGoogleDriveNow", PredefinedCategory.View)
        {
            Caption = "Drive Kütüphanesini Güncelle",
            ImageName = "Action_Refresh",
            ToolTip = "Google Drive'daki şablonları SQL Snapshot tablosuna eşitler."
        };
        _syncSnapshotAction.Execute += SyncSnapshotAction_Execute;
    }

    private async void SyncSnapshotAction_Execute(object sender, SimpleActionExecuteEventArgs e)
    {
        await UpdateGoogleDriveSnapshot();
    }

    private async Task UpdateGoogleDriveSnapshot()
    {
        if (ObjectSpace == null) return;

        try
        {
            var driveService = Application.ServiceProvider.GetRequiredService<GoogleDriveService>();

            var templateFolder = ObjectSpace.FindObject<GoogleFolders>(
                CriteriaOperator.Parse("SystemKey == 'TEMPLATES' OR Upper(Name) == 'TEMPLATES' OR Upper(Name) == 'ŞABLONLAR'"));

            string targetFolderId = templateFolder?.GoogleDriveFolderId ?? driveService.RootFolderId;

            if (string.IsNullOrEmpty(targetFolderId))
            {
                Application.ShowViewStrategy.ShowMessage("Tarama yapılacak geçerli bir Google Drive klasör ID'si bulunamadı.", InformationType.Warning);
                return;
            }

            var googleFiles = await driveService.GetAllGoogleTemplatesRecursiveAsync(targetFolderId);

            if (googleFiles != null && googleFiles.Any())
            {
                int addedCount = 0;

                foreach (var gFile in googleFiles.GroupBy(x => x.Id).Select(g => g.First()))
                {
                    var exists = ObjectSpace.FindObject<DriveTemplatesFiles>(
                        CriteriaOperator.Parse("GoogleFileId == ?", gFile.Id), true);

                    if (exists != null) continue;

                    var dbFile = ObjectSpace.CreateObject<DriveTemplatesFiles>();
                    dbFile.GoogleFileId = gFile.Id;
                    dbFile.FileName = gFile.Name;
                    dbFile.FolderName = gFile.ParentName;
                    dbFile.FolderId = gFile.ParentId;
                    dbFile.IsActive = true;
                    addedCount++;
                }

                ObjectSpace.CommitChanges();
                View.ObjectSpace.Refresh();

                if (addedCount > 0)
                {
                    Application.ShowViewStrategy.ShowMessage($"{addedCount} yeni şablon senkronize edildi!", InformationType.Success);
                }
                else
                {
                    Application.ShowViewStrategy.ShowMessage("Drive kütüphanesi güncel.", InformationType.Info);
                }
            }
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException("Drive Senkronizasyon Hatası: " + ex.Message);
        }
    }
}