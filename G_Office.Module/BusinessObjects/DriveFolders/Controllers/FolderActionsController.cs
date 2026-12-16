using System;
using System.Threading.Tasks;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Editors;
using DevExpress.Persistent.Base;
using G_Office.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace G_Office.Core.Controllers;

public class FolderActionsController : ObjectViewController<ObjectView, GoogleFolders>
{
    private PopupWindowShowAction createMainFolderAction;
    private PopupWindowShowAction createSubFolderAction;
    private SimpleAction deleteFolderAction;
    private SimpleAction syncTreeAction;

    public FolderActionsController()
    {
        // 1. ANA KLASÖR POPUP BUTONU
        createMainFolderAction = new PopupWindowShowAction(this, "CreateMainFolderAction", PredefinedCategory.View)
        {
            Caption = "Ana Klasör Oluştur",
            ImageName = "Action_New"
        };
        createMainFolderAction.CustomizePopupWindowParams += CreateMainFolderAction_CustomizePopupWindowParams;
        createMainFolderAction.Execute += CreateMainFolderAction_Execute;

        // 2. ALT KLASÖR POPUP BUTONU
        createSubFolderAction = new PopupWindowShowAction(this, "CreateSubFolderAction", PredefinedCategory.View)
        {
            Caption = "Alt Klasör Oluştur",
            ImageName = "Action_NewSubFolder"
        };
        createSubFolderAction.CustomizePopupWindowParams += CreateSubFolderAction_CustomizePopupWindowParams;
        createSubFolderAction.Execute += CreateSubFolderAction_Execute;

        // 3. SİLME BUTONU
        deleteFolderAction = new SimpleAction(this, "DeleteFolderAction", PredefinedCategory.View)
        {
            Caption = "Klasörü Sil",
            ImageName = "Action_Delete"
        };
        deleteFolderAction.Execute += DeleteFolderAction_Execute;

        // 4. DRIVE AĞACINI EŞİTLE / KUR BUTONU (Diğer controller'dan buraya taşındı)
        syncTreeAction = new SimpleAction(this, "SyncGoogleDriveTreeNow", PredefinedCategory.View)
        {
            Caption = "Drive Ağacını Eşitle / Kur",
            ImageName = "Action_Refresh",
            ToolTip = "Tenant kök klasörü ve alt sistem klasörlerini Google Drive ile senkronize eder."
        };
        syncTreeAction.Execute += SyncTreeAction_Execute;
    }

    protected override void OnActivated()
    {
        base.OnActivated();
        View.SelectionChanged += View_SelectionChanged;
        UpdateActionStates();
    }

    private void View_SelectionChanged(object sender, EventArgs e)
    {
        UpdateActionStates();
    }

    private void UpdateActionStates()
    {
        var selectedCount = View.SelectedObjects.Count;
        if (selectedCount == 0)
        {
            createMainFolderAction.Enabled["SelectionCriteria"] = true;
            createSubFolderAction.Enabled["SelectionCriteria"] = false;
            deleteFolderAction.Enabled["SelectionCriteria"] = false;
        }
        else if (selectedCount == 1)
        {
            createMainFolderAction.Enabled["SelectionCriteria"] = false;
            createSubFolderAction.Enabled["SelectionCriteria"] = true;
            deleteFolderAction.Enabled["SelectionCriteria"] = !(View.CurrentObject is GoogleFolders selected && selected.IsSystemFolder);
        }
    }

    private async void SyncTreeAction_Execute(object sender, SimpleActionExecuteEventArgs e)
    {
        try
        {
            var driveService = Application.ServiceProvider.GetRequiredService<GoogleDriveService>();
            var contextService = Application.ServiceProvider.GetService<ITenantContextService>();
            string tenantName = contextService?.TenantName ?? "Şirket";

            var seedService = new TenantDriveSeedService(driveService);
            await seedService.SeedTenantTreeAsync(ObjectSpace, tenantName);

            View.ObjectSpace.Refresh();
            Application.ShowViewStrategy.ShowMessage("Google Drive klasör ağacı başarıyla eşitlendi!", InformationType.Success);
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException($"Senkronizasyon Hatası: {ex.Message}");
        }
    }

    private void CreateMainFolderAction_CustomizePopupWindowParams(object sender, CustomizePopupWindowParamsEventArgs e)
    {
        var driveService = Application.ServiceProvider.GetService<GoogleDriveService>();
        if (driveService == null) return;

        var rootFolderInDb = GetOrCreateRootFolder(View.ObjectSpace, driveService);

        IObjectSpace popupOS = Application.CreateObjectSpace(typeof(GoogleFolders));
        GoogleFolders newFolder = popupOS.CreateObject<GoogleFolders>();
        newFolder.Name = "Yeni Ana Klasör";
        newFolder.ParentFolder = popupOS.GetObject(rootFolderInDb);

        DetailView dv = Application.CreateDetailView(popupOS, newFolder);
        dv.ViewEditMode = ViewEditMode.Edit;
        e.View = dv;
    }

    private void CreateMainFolderAction_Execute(object sender, PopupWindowShowActionExecuteEventArgs e)
    {
        GoogleFolders savedFolder = (GoogleFolders)e.PopupWindowViewCurrentObject;
        IObjectSpace popupOS = e.PopupWindowView.ObjectSpace;

        var driveService = Application.ServiceProvider.GetService<GoogleDriveService>();

        try
        {
            GoogleFolders rootFolder = GetOrCreateRootFolder(popupOS, driveService);
            savedFolder.ParentFolder = rootFolder;

            string newGoogleId = Task.Run(async () =>
                await driveService.CreateFolderAsync(savedFolder.Name, driveService.RootFolderId)
            ).GetAwaiter().GetResult();

            savedFolder.GoogleDriveFolderId = newGoogleId;
            popupOS.CommitChanges();

            View.ObjectSpace.Refresh();
            Application.ShowViewStrategy.ShowMessage("Ana Klasör başarıyla oluşturuldu!");
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException($"Google Drive İşlem Hatası: {ex.Message}");
        }
    }

    private void CreateSubFolderAction_CustomizePopupWindowParams(object sender, CustomizePopupWindowParamsEventArgs e)
    {
        var selectedFolder = (GoogleFolders)View.CurrentObject;
        if (selectedFolder == null) return;

        IObjectSpace popupOS = Application.CreateObjectSpace(typeof(GoogleFolders));
        GoogleFolders newFolder = popupOS.CreateObject<GoogleFolders>();
        newFolder.Name = "Yeni Alt Klasör";
        newFolder.ParentFolder = popupOS.GetObject(selectedFolder);

        DetailView dv = Application.CreateDetailView(popupOS, newFolder);
        dv.ViewEditMode = ViewEditMode.Edit;
        e.View = dv;
    }

    private void CreateSubFolderAction_Execute(object sender, PopupWindowShowActionExecuteEventArgs e)
    {
        GoogleFolders savedFolder = (GoogleFolders)e.PopupWindowViewCurrentObject;
        IObjectSpace popupOS = e.PopupWindowView.ObjectSpace;

        var driveService = Application.ServiceProvider.GetService<GoogleDriveService>();

        try
        {
            string parentGoogleId = savedFolder.ParentFolder?.GoogleDriveFolderId ?? driveService.RootFolderId;

            string newGoogleId = Task.Run(async () =>
                await driveService.CreateFolderAsync(savedFolder.Name, parentGoogleId)
            ).GetAwaiter().GetResult();

            savedFolder.GoogleDriveFolderId = newGoogleId;
            popupOS.CommitChanges();

            View.ObjectSpace.Refresh();
            Application.ShowViewStrategy.ShowMessage("Alt Klasör başarıyla oluşturuldu!");
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException($"Google Drive İşlem Hatası: {ex.Message}");
        }
    }

    private void DeleteFolderAction_Execute(object sender, SimpleActionExecuteEventArgs e)
    {
        var currentFolder = (GoogleFolders)View.CurrentObject;
        if (currentFolder == null) return;

        var driveService = Application.ServiceProvider.GetService<GoogleDriveService>();
        if (driveService == null) return;

        if (currentFolder.IsSystemFolder || currentFolder.GoogleDriveFolderId == driveService.RootFolderId)
        {
            throw new UserFriendlyException("Sistem klasörleri silinemez!");
        }

        if (string.IsNullOrEmpty(currentFolder.GoogleDriveFolderId))
        {
            View.ObjectSpace.Delete(currentFolder);
            View.ObjectSpace.CommitChanges();
            View.ObjectSpace.Refresh();
            return;
        }

        try
        {
            Task.Run(async () =>
            {
                try { await driveService.DeleteFolderAsync(currentFolder.GoogleDriveFolderId); } catch { }
            }).GetAwaiter().GetResult();

            View.ObjectSpace.Delete(currentFolder);
            View.ObjectSpace.CommitChanges();
            View.ObjectSpace.Refresh();

            Application.ShowViewStrategy.ShowMessage("Klasör sistemden kaldırıldı.");
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException($"Klasör silinirken hata oluştu: {ex.Message}");
        }
    }

    private GoogleFolders GetOrCreateRootFolder(IObjectSpace os, GoogleDriveService driveService)
    {
        var root = os.FirstOrDefault<GoogleFolders>(f => f.GoogleDriveFolderId == driveService.RootFolderId || f.SystemKey == "ROOT");
        if (root == null)
        {
            var contextService = Application.ServiceProvider.GetService<ITenantContextService>();
            string tenantName = contextService?.TenantName ?? "Şirket";

            root = os.CreateObject<GoogleFolders>();
            root.Name = $"{tenantName} [ROOT]";
            root.GoogleDriveFolderId = driveService.RootFolderId;
            root.SystemKey = "ROOT";
            root.IsSystemFolder = true;
            os.CommitChanges();
        }
        return root;
    }

    protected override void OnDeactivated()
    {
        View.SelectionChanged -= View_SelectionChanged;
        base.OnDeactivated();
    }
}