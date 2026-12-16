using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using G_Office.Core; // 🎯 FIX: Eksik olan using eklendi

namespace G_Office.Core.Services;

public static class UserFolderPermissionService
{
    // 🎯 1. KULLANICI İÇİN TÜM ANA KLASÖRLERİ EŞİTLE (User Screen)
    public static int SyncFoldersForUser(IObjectSpace objectSpace, ApplicationUser user)
    {
        var level1Folders = objectSpace.GetObjects<GoogleFolders>(
            CriteriaOperator.Parse("ParentFolder is not null and ParentFolder.ParentFolder is null"));

        if (!level1Folders.Any())
        {
            level1Folders = objectSpace.GetObjects<GoogleFolders>(
                CriteriaOperator.Parse("ParentFolder is not null and ParentFolder.Name like '%[ROOT]%'"));
        }

        int addedCount = 0;
        foreach (var folder in level1Folders)
        {
            bool exists = user.DrivePermissions.Any(p => p.Folder != null && p.Folder.Oid == folder.Oid);
            if (!exists)
            {
                var newPermission = objectSpace.CreateObject<UserFolderPermission>();
                newPermission.User = user;
                newPermission.Folder = folder;
                newPermission.Role = DrivePermissionRole.None; // Varsayılan "Yetki Yok"

                user.DrivePermissions.Add(newPermission);
                addedCount++;
            }
        }
        return addedCount;
    }

    // 🎯 2. KLASÖR İÇİN TÜM AKTİF KULLANICILARI EŞİTLE (Folder Screen)
    public static int SyncUsersForFolder(IObjectSpace objectSpace, GoogleFolders folder)
    {
        var activeUsers = objectSpace.GetObjects<ApplicationUser>(CriteriaOperator.Parse("IsActive == true"));
        int addedCount = 0;

        foreach (var user in activeUsers)
        {
            bool exists = folder.UserPermissions.Any(p => p.User != null && p.User.Oid == user.Oid);
            if (!exists)
            {
                var newPermission = objectSpace.CreateObject<UserFolderPermission>();
                newPermission.Folder = folder;
                newPermission.User = user;

                if (user.UserName.StartsWith("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    newPermission.Role = DrivePermissionRole.Writer;
                }
                else
                {
                    newPermission.Role = DrivePermissionRole.None;
                }

                folder.UserPermissions.Add(newPermission);
                addedCount++;
            }
        }
        return addedCount;
    }

    // 🎯 3. DEĞİŞEN YETKİLERİ GOOGLE DRIVE API'YE YANSIT (Evrensel API Motoru)
    public static async Task ProcessDrivePermissionsAsync(
        GoogleDriveService driveService,
        List<UserFolderPermission> deletedPermissions,
        List<UserFolderPermission> modifiedPermissions)
    {
        if (driveService == null) return;

        // A. SİLİNEN SATIRLAR (Google Drive'dan Yetkiyi Kaldır - Revoke)
        foreach (var delPerm in deletedPermissions)
        {
            string email = delPerm.User?.GoogleEmail;
            string folderId = delPerm.Folder?.GoogleDriveFolderId;

            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(folderId))
            {
                await driveService.RevokeAccessByIdAsync(folderId, email).ConfigureAwait(false);
            }
        }

        // B. EKLENEN VEYA ROLÜ DEĞİŞTİRİLEN SATIRLAR
        foreach (var modPerm in modifiedPermissions)
        {
            string email = modPerm.User?.GoogleEmail;
            string folderId = modPerm.Folder?.GoogleDriveFolderId;

            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(folderId))
            {
                if (modPerm.Role == DrivePermissionRole.None)
                {
                    await driveService.RevokeAccessByIdAsync(folderId, email).ConfigureAwait(false);
                }
                else
                {
                    string roleString = modPerm.Role.ToString().ToLower();
                    await driveService.UpdateOrGrantAccessAsync(folderId, email, roleString).ConfigureAwait(false);
                }
            }
        }
    }
}