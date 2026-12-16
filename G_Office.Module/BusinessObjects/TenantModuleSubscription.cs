using System;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

public class TenantModuleSubscription : BaseObject
{
    public TenantModuleSubscription(Session session) : base(session) { }

    private ApplicationTenant tenant;
    [Association("Tenant-Subscriptions")]
    public ApplicationTenant Tenant
    {
        get => tenant;
        set => SetPropertyValue(nameof(Tenant), ref tenant, value);
    }

    private ModuleDefinition module;
    public ModuleDefinition Module
    {
        get => module;
        set => SetPropertyValue(nameof(Module), ref module, value);
    }

    private bool isActive = true;
    public bool IsActive
    {
        get => isActive;
        set => SetPropertyValue(nameof(IsActive), ref isActive, value);
    }

    private DateTime expirationDate = DateTime.Now.AddYears(1);
    public DateTime ExpirationDate
    {
        get => expirationDate;
        set => SetPropertyValue(nameof(ExpirationDate), ref expirationDate, value);
    }
}