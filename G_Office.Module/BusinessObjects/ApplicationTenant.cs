using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.BaseImpl.MultiTenancy;
using DevExpress.Xpo;

public class ApplicationTenant : Tenant
{
    public ApplicationTenant(Session session) : base(session) { }

    // Google Service Account JSON Dosyası
    private FileData googleDriveKeyFile;
    [ExpandObjectMembers(ExpandObjectMembers.Never)]
    [Persistent("GoogleDriveKeyFile")]
    public FileData GoogleDriveKeyFile
    {
        get => googleDriveKeyFile;
        set => SetPropertyValue(nameof(GoogleDriveKeyFile), ref googleDriveKeyFile, value);
    }

    private string googleBaseFolderId;
    [Size(255)]
    public string GoogleBaseFolderId
    {
        get => googleBaseFolderId;
        set => SetPropertyValue(nameof(GoogleBaseFolderId), ref googleBaseFolderId, value);
    }

    private bool isGoogleDriveActive;
    public bool IsGoogleDriveActive
    {
        get => isGoogleDriveActive;
        set => SetPropertyValue(nameof(IsGoogleDriveActive), ref isGoogleDriveActive, value);
    }

    private bool isAdminTenant;
    public bool IsAdminTenant
    {
        get => isAdminTenant;
        set => SetPropertyValue(nameof(IsAdminTenant), ref isAdminTenant, value);
    }

    // --- YENİ EKLENEN MODÜL ABONELİK İLİŞKİSİ ---
    [Association("Tenant-Subscriptions"), Aggregated]
    public XPCollection<TenantModuleSubscription> Subscriptions
    {
        get => GetCollection<TenantModuleSubscription>(nameof(Subscriptions));
    }
}