using System;
using System.Linq;
using System.Threading.Tasks;
using DevExpress.ExpressApp;
using G_Office.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace G_Office.Core.Controllers;

public class DrivePermissionSaveController : ViewController
{
    protected override void OnActivated()
    {
        base.OnActivated();
        ObjectSpace.Committing += ObjectSpace_Committing;
    }

    protected override void OnDeactivated()
    {
        ObjectSpace.Committing -= ObjectSpace_Committing;
        base.OnDeactivated();
    }

    private void ObjectSpace_Committing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        var deletedPermissions = ObjectSpace.GetObjectsToDelete(true)
            .OfType<UserFolderPermission>()
            .ToList();

        var modifiedPermissions = ObjectSpace.GetObjectsToSave(true)
            .OfType<UserFolderPermission>()
            .ToList();

        if (!deletedPermissions.Any() && !modifiedPermissions.Any()) return;

        var driveService = Application.ServiceProvider.GetService<GoogleDriveService>();
        var tenantContext = Application.ServiceProvider.GetService<ITenantContextService>();

        if (driveService != null && tenantContext?.TenantObject is ApplicationTenant tenant)
        {
            driveService.Initialize(tenant);

            Task.Run(async () =>
            {
                await UserFolderPermissionService.ProcessDrivePermissionsAsync(driveService, deletedPermissions, modifiedPermissions);
            }).GetAwaiter().GetResult();
        }
    }
}