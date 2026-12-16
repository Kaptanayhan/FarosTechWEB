using System;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using G_Office.Core.Services;

namespace G_Office.Core.Controllers;

public class UserFolderPermissionUIController : ViewController
{
    private SimpleAction _syncUserFoldersAction;
    private SimpleAction _syncFolderUsersAction;

    public UserFolderPermissionUIController()
    {
        // 1. KULLANICI EKRANINDAKİ BUTON
        _syncUserFoldersAction = new SimpleAction(this, "SyncUserFoldersAction", PredefinedCategory.View)
        {
            Caption = "Ana Klasörleri Senkronize Et",
            ImageName = "Action_Refresh",
            TargetViewId = "ApplicationUser_DrivePermissions_ListView",
            TargetViewNesting = Nesting.Nested
        };
        _syncUserFoldersAction.Execute += SyncUserFoldersAction_Execute;

        // 2. KLASÖR EKRANINDAKİ BUTON
        _syncFolderUsersAction = new SimpleAction(this, "SyncFolderUsersAction", PredefinedCategory.Edit)
        {
            Caption = "Kullanıcı Yetkilerini Eşitle",
            ImageName = "Action_Grant",
            TargetObjectType = typeof(GoogleFolders),
            TargetViewType = ViewType.DetailView
        };
        _syncFolderUsersAction.Execute += SyncFolderUsersAction_Execute;
    }

    private void SyncUserFoldersAction_Execute(object sender, SimpleActionExecuteEventArgs e)
    {
        // 🎯 FIX: View nesnesi ListView'e dökülerek CollectionSource erişilebilir hale getirildi
        if (View is ListView listView && (listView.CollectionSource as PropertyCollectionSource)?.MasterObject is ApplicationUser user)
        {
            int added = UserFolderPermissionService.SyncFoldersForUser(ObjectSpace, user);
            if (added > 0)
            {
                ObjectSpace.CommitChanges();
                View.Refresh();
                Application.ShowViewStrategy.ShowMessage($"{added} adet ana klasör eklendi.", InformationType.Success);
            }
            else
            {
                Application.ShowViewStrategy.ShowMessage("Liste zaten güncel.", InformationType.Info);
            }
        }
    }
    private void SyncFolderUsersAction_Execute(object sender, SimpleActionExecuteEventArgs e)
    {
        if (View.CurrentObject is GoogleFolders folder)
        {
            int added = UserFolderPermissionService.SyncUsersForFolder(ObjectSpace, folder);
            if (added > 0)
            {
                ObjectSpace.CommitChanges();
                View.Refresh();
                Application.ShowViewStrategy.ShowMessage($"{added} adet kullanıcı listeye eklendi.", InformationType.Success);
            }
            else
            {
                Application.ShowViewStrategy.ShowMessage("Kullanıcı listesi zaten güncel.", InformationType.Info);
            }
        }
    }
}