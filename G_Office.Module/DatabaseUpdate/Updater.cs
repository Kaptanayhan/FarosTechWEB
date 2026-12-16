using DevExpress.ExpressApp;
using DevExpress.ExpressApp.MultiTenancy;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Security.Strategy;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Updating;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.BaseImpl.MultiTenancy;
using DevExpress.Persistent.BaseImpl.PermissionPolicy;
using G_Office.Core;
using G_Office.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace G_Office.Core.DatabaseUpdate;

public class Updater : ModuleUpdater
{
    public Updater(IObjectSpace objectSpace, Version currentDBVersion) :
        base(objectSpace, currentDBVersion)
    {
    }

    public override void UpdateDatabaseAfterUpdateSchema()
    {
        base.UpdateDatabaseAfterUpdateSchema();

        if (!ObjectSpace.CanInstantiate(typeof(ApplicationUser)))
        {
            return;
        }

#if !RELEASE
        // System DB (Ana Sistem Veritabanı) Seviyesi
        if (TenantName == null)
        {
            _ = CreateTenant("company1.com", "G_Office_company1");
            _ = CreateTenant("company2.com", "G_Office_company2");

            CreateModuleIfNotExist("CLASS_FIRM", "Class Üretim Modülü", "Class firması özel üretim ve takip modülü");
            CreateModuleIfNotExist("BAYRAK_FIRM", "Bayrak Üretim Modülü", "Bayrak firması özel modülü");
            CreateModuleIfNotExist("CLASS_ACCOUNT", "Class Muhasebe Modülü", "Class firması muhasebe ve cari yönetimi");

            ObjectSpace.CommitChanges();
        }
#endif

        var adminRole = CreateAdminRole();
        UserManager userManager = ObjectSpace.ServiceProvider.GetRequiredService<UserManager>();

        if (TenantName != null)
        {
            var defaultRole = CreateDefaultRole();

            string userName = $"User@{TenantName}";
            if (userManager.FindUserByName<ApplicationUser>(ObjectSpace, userName) == null)
            {
                string EmptyPassword = "";
                _ = userManager.CreateUser<ApplicationUser>(ObjectSpace, userName, EmptyPassword, (user) => {
                    user.Roles.Add(defaultRole);
                });
            }

            // Tenant DB için Ortak Core Seed Verilerini Yükle
            RunCoreSeeds();
        }

        string adminUserName = TenantName != null ? $"Admin@{TenantName}" : "Admin";
        if (userManager.FindUserByName<ApplicationUser>(ObjectSpace, adminUserName) == null)
        {
            string EmptyPassword = "";
            _ = userManager.CreateUser<ApplicationUser>(ObjectSpace, adminUserName, EmptyPassword, (user) => {
                user.Roles.Add(adminRole);
            });
        }

        ObjectSpace.CommitChanges();
    }

    // --- CORE SEED YÖNETİMİ ---

    private void RunCoreSeeds()
    {
        TitleSeed.Run(ObjectSpace);
        DepartmentSeed.Run(ObjectSpace);
        CompanyTypeSeed.Run(ObjectSpace);

        // 🎯 DEADLOCK ÖNLEYİCİ GOOGLE DRIVE SEED ÇAĞRISI
        try
        {
            var driveService = ObjectSpace.ServiceProvider.GetService<GoogleDriveService>();
            if (driveService != null && !string.IsNullOrEmpty(driveService.RootFolderId))
            {
                var seedService = new TenantDriveSeedService(driveService);

                // 🚀 Task.Run ile web sunucusunun ana thread'inin kilitlenmesini engelliyoruz
                System.Threading.Tasks.Task.Run(async () =>
                {
                    await seedService.SeedTenantTreeAsync(ObjectSpace, TenantName ?? "Şirket");
                }).GetAwaiter().GetResult();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Google Drive Tree Seed Hatası: {ex.Message}");
        }
    }
    // --- YARDIMCI METOTLAR ---

    private ApplicationTenant CreateTenant(string tenantName, string databaseName)
    {
        var tenant = ObjectSpace.FirstOrDefault<ApplicationTenant>(t => t.Name == tenantName);
        if (tenant == null)
        {
            tenant = ObjectSpace.CreateObject<ApplicationTenant>();
            tenant.Name = tenantName;
            tenant.ConnectionString = $"Data Source=my-sql-server,1433;Initial Catalog={databaseName};User ID=sa;Password=FarosSysAdmin1961!;TrustServerCertificate=True;Persist Security Info=True;";
        }
        return tenant;
    }

    private ModuleDefinition CreateModuleIfNotExist(string moduleCode, string name, string description)
    {
        var module = ObjectSpace.FirstOrDefault<ModuleDefinition>(m => m.ModuleCode == moduleCode);
        if (module == null)
        {
            module = ObjectSpace.CreateObject<ModuleDefinition>();
            module.ModuleCode = moduleCode;
            module.Name = name;
            module.Description = description;
        }
        return module;
    }

    private PermissionPolicyRole CreateAdminRole()
    {
        PermissionPolicyRole adminRole = ObjectSpace.FirstOrDefault<PermissionPolicyRole>(r => r.Name == "Administrators");
        if (adminRole == null)
        {
            adminRole = ObjectSpace.CreateObject<PermissionPolicyRole>();
            adminRole.Name = "Administrators";
            adminRole.IsAdministrative = true;
        }
        return adminRole;
    }

    private PermissionPolicyRole CreateDefaultRole()
    {
        PermissionPolicyRole defaultRole = ObjectSpace.FirstOrDefault<PermissionPolicyRole>(role => role.Name == "Default");
        if (defaultRole == null)
        {
            defaultRole = ObjectSpace.CreateObject<PermissionPolicyRole>();
            defaultRole.Name = "Default";

            defaultRole.AddObjectPermissionFromLambda<ApplicationUser>(SecurityOperations.Read, cm => cm.Oid == (Guid)CurrentUserIdOperator.CurrentUserId(), SecurityPermissionState.Allow);
            defaultRole.AddNavigationPermission(@"Application/NavigationItems/Items/Default/Items/MyDetails", SecurityPermissionState.Allow);
            defaultRole.AddMemberPermissionFromLambda<ApplicationUser>(SecurityOperations.Write, "ChangePasswordOnFirstLogon", cm => cm.Oid == (Guid)CurrentUserIdOperator.CurrentUserId(), SecurityPermissionState.Allow);
            defaultRole.AddMemberPermissionFromLambda<ApplicationUser>(SecurityOperations.Write, "StoredPassword", cm => cm.Oid == (Guid)CurrentUserIdOperator.CurrentUserId(), SecurityPermissionState.Allow);
            defaultRole.AddTypePermissionsRecursively<PermissionPolicyRole>(SecurityOperations.Read, SecurityPermissionState.Deny);
            defaultRole.AddObjectPermission<ModelDifference>(SecurityOperations.ReadWriteAccess, "UserId = ToStr(CurrentUserId())", SecurityPermissionState.Allow);
            defaultRole.AddObjectPermission<ModelDifferenceAspect>(SecurityOperations.ReadWriteAccess, "Owner.UserId = ToStr(CurrentUserId())", SecurityPermissionState.Allow);
            defaultRole.AddTypePermissionsRecursively<ModelDifference>(SecurityOperations.Create, SecurityPermissionState.Allow);
            defaultRole.AddTypePermissionsRecursively<ModelDifferenceAspect>(SecurityOperations.Create, SecurityPermissionState.Allow);
            defaultRole.AddTypePermission<AuditDataItemPersistent>(SecurityOperations.Read, SecurityPermissionState.Deny);
            defaultRole.AddObjectPermissionFromLambda<AuditDataItemPersistent>(SecurityOperations.Read, a => a.UserId == CurrentUserIdOperator.CurrentUserId().ToString(), SecurityPermissionState.Allow);
            defaultRole.AddTypePermission<AuditedObjectWeakReference>(SecurityOperations.Read, SecurityPermissionState.Allow);
        }
        return defaultRole;
    }

    Guid? TenantId => ObjectSpace.ServiceProvider.GetRequiredService<ITenantProvider>().TenantId;
    string TenantName => ObjectSpace.ServiceProvider.GetRequiredService<ITenantProvider>().TenantName;

    public override void UpdateDatabaseBeforeUpdateSchema()
    {
        base.UpdateDatabaseBeforeUpdateSchema();
    }
}