using System;
using System.Linq;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.MultiTenancy;
using DevExpress.ExpressApp.Updating;
using Microsoft.Extensions.DependencyInjection;

namespace CONSULTANCY.DatabaseUpdate;

public class Updater : ModuleUpdater
{
    public Updater(IObjectSpace objectSpace, Version currentDBVersion) :
        base(objectSpace, currentDBVersion)
    {
    }

    public override void UpdateDatabaseAfterUpdateSchema()
    {
        var tenantProvider = ObjectSpace.ServiceProvider?.GetService<ITenantProvider>();

        if (tenantProvider != null && tenantProvider.TenantObject is ApplicationTenant tenant && !tenant.IsAdminTenant)
        {
            bool hasSubscription = tenant.Subscriptions != null && tenant.Subscriptions.Any(s =>
                s.Module != null &&
                string.Equals(s.Module.ModuleCode, "CONSULTANCY", StringComparison.OrdinalIgnoreCase) &&
                s.IsActive &&
                (s.ExpirationDate == null || s.ExpirationDate > DateTime.Now));

            if (!hasSubscription)
            {
                return;
            }
        }

        base.UpdateDatabaseAfterUpdateSchema();
    }

    public override void UpdateDatabaseBeforeUpdateSchema()
    {
        base.UpdateDatabaseBeforeUpdateSchema();
    }
}