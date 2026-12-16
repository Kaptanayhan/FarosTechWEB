using DevExpress.ExpressApp.MultiTenancy;

public class TenantContextService : ITenantContextService
{
    private readonly ITenantProvider tenantProvider;

    public TenantContextService(ITenantProvider tenantProvider)
    {
        this.tenantProvider = tenantProvider;
    }
    // 👈 YENİ EKLENEN METOTLAR:
    public List<string> GetActiveModuleCodes()
    {
        var tenant = tenantProvider?.TenantObject as ApplicationTenant;
        if (tenant == null || tenant.IsAdminTenant)
        {
            return new List<string>();
        }

        // System DB'deki Subscriptions ilişkisinden aktif olanları süzüyoruz
        return tenant.Subscriptions
            .Where(s => s.IsActive && (s.ExpirationDate == null || s.ExpirationDate > DateTime.Now))
            .Select(s => s.Module?.ModuleCode)
            .Where(code => !string.IsNullOrEmpty(code))
            .ToList();
    }

    public bool HasModuleSubscription(string moduleCode)
    {
        if (IsAdminTenant) return true; // Host Admin her modüle erişebilir

        var activeModules = GetActiveModuleCodes();
        return activeModules.Contains(moduleCode);
    }
    public object TenantObject => tenantProvider?.TenantObject;
    public Guid? TenantId =>
        tenantProvider?.TenantId;
    public string? TenantName => tenantProvider?.TenantName;
    public bool IsAdminTenant
    {
        get
        {
            var tenant = tenantProvider?.TenantObject as ApplicationTenant;
            return tenant?.IsAdminTenant ?? false;
        }
    }

}
