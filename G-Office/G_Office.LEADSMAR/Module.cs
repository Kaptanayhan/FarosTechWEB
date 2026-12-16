using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Model.Core;
using DevExpress.ExpressApp.Model.DomainLogics;
using DevExpress.ExpressApp.Model.NodeGenerators;
using DevExpress.ExpressApp.MultiTenancy;
using DevExpress.ExpressApp.Updating;
using DevExpress.ExpressApp.Xpo;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;
using G_Office.Core;
using G_Office.Core.Services;
using LEADSMAR.BusinessObjects;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;

namespace LEADSMAR;

public sealed class LEADSMARModule : ModuleBase
{
    public const string ModuleCode = "LEADSMAR";

    public LEADSMARModule()
    {
        AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.BaseObject));
        AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.AuditDataItemPersistent));
        AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.AuditedObjectWeakReference));
        AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.FileData));
        AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.FileAttachmentBase));
        AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.Event));
        AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.Resource));
        AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.HCategory));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.SystemModule.SystemModule));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.AuditTrail.AuditTrailModule));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.Objects.BusinessClassLibraryCustomizationModule));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.CloneObject.CloneObjectModule));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.ConditionalAppearance.ConditionalAppearanceModule));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.Dashboards.DashboardsModule));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.Notifications.NotificationsModule));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.Office.OfficeModule));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.ReportsV2.ReportsModuleV2));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.Scheduler.SchedulerModuleBase));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.StateMachine.StateMachineModule));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.Validation.ValidationModule));
        RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.ViewVariantsModule.ViewVariantsModule));
        DevExpress.Persistent.BaseImpl.AssemblyLoadHelper.ForceLoadXPOAssemblies();
    }

    public override IEnumerable<ModuleUpdater> GetModuleUpdaters(IObjectSpace objectSpace, Version versionFromDB)
    {
        ModuleUpdater updater = new DatabaseUpdate.Updater(objectSpace, versionFromDB);
        return new ModuleUpdater[] { updater };
    }

    public override void Setup(XafApplication application)
    {
        base.Setup(application);
        // 🎯 LEADSMAR MODÜLÜNÜN İHTİYAÇ DUYDUĞU KLASÖRLER
        // 1. Parametre: Klasörün Ekranda/Drive'da Görünecek Adı
        // 2. Parametre: SystemKey (Kod içinden bu klasörü bulmak için benzersiz anahtar)
        // 3. Parametre: ParentSystemKey (Hangi klasörün altına açılacağı. Varsayılan: "ROOT")

        // Ana Gemi Klasörü (ROOT altına)
        FolderSeedRegistry.Register("SHIPS", "SHIPS_MAIN", "ROOT");
        FolderSeedRegistry.Register("CREW", "CREW_MAIN", "ROOT");
        FolderSeedRegistry.Register("SERVICE REQUESTS", "SERVICE_MAIN", "ROOT"); 
        FolderSeedRegistry.Register("COMPANIES", "COMP_MAIN", "ROOT");
        FolderSeedRegistry.Register("ACCOUNT", "ACC_MAIN", "ROOT");

        // Gemi Klasörünün Altına Açılacak Alt Klasörler (ParentSystemKey = "SHIPS_MAIN")
        FolderSeedRegistry.Register("CERTIFICATES", "SHIP_CERTS", "SHIPS_MAIN");
        //FolderSeedRegistry.Register("Personel Listeleri", "CREW_LISTS", "SHIPS_MAIN");
        // FolderSeedRegistry.Register("Teknik Raporlar", "TECH_REPORTS", "SHIPS_MAIN");
    }

    public override void CustomizeTypesInfo(ITypesInfo typesInfo)
    {
        base.CustomizeTypesInfo(typesInfo);
        CalculatedPersistentAliasHelper.CustomizeTypesInfo(typesInfo);

        try
        {
            var tenantProvider = Application?.ServiceProvider?.GetService<ITenantProvider>();

            if (tenantProvider != null && tenantProvider.TenantObject is ApplicationTenant tenant && !tenant.IsAdminTenant)
            {
                bool hasSubscription = tenant.Subscriptions != null && tenant.Subscriptions.Any(s =>
                    s.Module != null &&
                    string.Equals(s.Module.ModuleCode, ModuleCode, StringComparison.OrdinalIgnoreCase) &&
                    s.IsActive &&
                    (s.ExpirationDate == null || s.ExpirationDate > DateTime.Now));

                if (!hasSubscription)
                {
                    var moduleTypes = typesInfo.PersistentTypes
                        .Where(t => t.Type != null && t.Type.Namespace != null && t.Type.Namespace.StartsWith("LEADSMAR"));

                    foreach (var typeInfo in moduleTypes)
                    {
                        ((TypeInfo)typeInfo).AddAttribute(new DevExpress.Xpo.NonPersistentAttribute());
                    }
                }
            }
        }
        catch
        {
        }
    }
}