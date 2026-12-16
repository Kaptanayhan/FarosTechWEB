public interface ITenantContextService
{
    Guid? TenantId { get; }
    bool IsAdminTenant { get; }
    string TenantName { get; }
    object TenantObject { get; }

    // 👈 YENİ EKLENEN KISIMLAR:
    List<string> GetActiveModuleCodes();
    bool HasModuleSubscription(string moduleCode);
}