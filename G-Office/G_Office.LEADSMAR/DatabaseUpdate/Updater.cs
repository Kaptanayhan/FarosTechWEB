using System;
using System.Linq;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Updating;
using DevExpress.ExpressApp.MultiTenancy;
using Microsoft.Extensions.DependencyInjection;
using G_Office.Core;

namespace LEADSMAR.DatabaseUpdate;

public class Updater : ModuleUpdater
{
    public Updater(IObjectSpace objectSpace, Version currentDBVersion) :
        base(objectSpace, currentDBVersion)
    {
    }

    public override void UpdateDatabaseAfterUpdateSchema()
    {
        // --- Multi-Tenancy ve Abonelik (Subscription) Kontrolü ---
        var tenantProvider = ObjectSpace.ServiceProvider?.GetService<ITenantProvider>();

        if (tenantProvider != null && tenantProvider.TenantObject is ApplicationTenant tenant && !tenant.IsAdminTenant)
        {
            bool hasSubscription = tenant.Subscriptions != null && tenant.Subscriptions.Any(s =>
                s.Module != null &&
                string.Equals(s.Module.ModuleCode, "LEADSMAR", StringComparison.OrdinalIgnoreCase) &&
                s.IsActive &&
                (s.ExpirationDate == null || s.ExpirationDate > DateTime.Now));

            if (!hasSubscription)
            {
                return;
            }
        }

        base.UpdateDatabaseAfterUpdateSchema();

        RunLeadsmarSeeds();

        ObjectSpace.CommitChanges();
    }

    private void RunLeadsmarSeeds()
    {
        CrewRankSeed.Run(ObjectSpace);
        DutyLevelSeed.Run(ObjectSpace);
        EndorsementSeed.Run(ObjectSpace);
        ApprovedDocumentTypeSeed.Run(ObjectSpace);
        OfficialStatementTypeSeed.Run(ObjectSpace);
        ShipStatusSeed.Run(ObjectSpace);
        FlagSeed.Run(ObjectSpace);
        ShipTypeSeed.Run(ObjectSpace);
        CertificateTypeSeed.Run(ObjectSpace);
    }

    public override void UpdateDatabaseBeforeUpdateSchema()
    {
        base.UpdateDatabaseBeforeUpdateSchema();
    }
}