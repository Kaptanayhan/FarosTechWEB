using System;
using System.Threading.Tasks;
using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using G_Office.Core;

namespace G_Office.Core.Services;

public class TenantDriveSeedService
{
    private readonly GoogleDriveService _driveService;

    public TenantDriveSeedService(GoogleDriveService driveService)
    {
        _driveService = driveService;
    }

    public async Task SeedTenantTreeAsync(IObjectSpace objectSpace, string tenantName)
    {
        string rootDriveId = _driveService.RootFolderId;
        if (string.IsNullOrEmpty(rootDriveId)) return;

        // 1. KÖK (ROOT) KLASÖRÜ VAR MI KONTROL ET
        var rootFolder = objectSpace.FindObject<GoogleFolders>(
            CriteriaOperator.Parse("GoogleDriveFolderId == ? OR SystemKey == 'ROOT'", rootDriveId));

        if (rootFolder == null)
        {
            rootFolder = objectSpace.CreateObject<GoogleFolders>();
            rootFolder.Name = $"{tenantName} [ROOT]";
            rootFolder.GoogleDriveFolderId = rootDriveId;
            rootFolder.SystemKey = "ROOT";
            rootFolder.IsSystemFolder = true;
            rootFolder.FullPath = $"/{rootFolder.Name}";
            objectSpace.CommitChanges();
        }

        // 2. REGISTER OLMUŞ TANIMLARI GEZ
        var seedDefinitions = FolderSeedRegistry.GetDefinitions();

        foreach (var seed in seedDefinitions)
        {
            var existingFolder = objectSpace.FindObject<GoogleFolders>(
                CriteriaOperator.Parse("SystemKey == ?", seed.SystemKey));

            if (existingFolder != null) continue; // Varsa HİÇBİR ŞEY YAPMA, es geç!

            GoogleFolders parentFolder = null;
            if (!string.IsNullOrEmpty(seed.ParentSystemKey))
            {
                parentFolder = objectSpace.FindObject<GoogleFolders>(
                    CriteriaOperator.Parse("SystemKey == ?", seed.ParentSystemKey));
            }

            parentFolder ??= rootFolder;
            string parentDriveId = parentFolder.GoogleDriveFolderId;

            // 🚀 ConfigureAwait(false) ile kilitlenmeyi engelliyoruz
            string createdDriveId = await _driveService.GetOrCreateFolderAsync(seed.Name, parentDriveId).ConfigureAwait(false);

            var newFolder = objectSpace.CreateObject<GoogleFolders>();
            newFolder.Name = seed.Name;
            newFolder.GoogleDriveFolderId = createdDriveId;
            newFolder.ParentFolder = parentFolder;
            newFolder.ParentGoogleDriveFolderId = parentDriveId;
            newFolder.SystemKey = seed.SystemKey;
            newFolder.IsSystemFolder = true;
            newFolder.UpdateFullPath();

            objectSpace.CommitChanges();
        }
    }
}