using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Security;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.PermissionPolicy;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using System.ComponentModel;

namespace G_Office.Core;

[MapInheritance(MapInheritanceType.ParentTable)]
[DefaultProperty(nameof(UserName))]
public class ApplicationUser : PermissionPolicyUser, ISecurityUserWithLoginInfo, ISecurityUserLockout
{
    private int accessFailedCount;
    private DateTime lockoutEnd;

    public ApplicationUser(Session session) : base(session) { }

    [Browsable(false)]
    public int AccessFailedCount
    {
        get { return accessFailedCount; }
        set { SetPropertyValue(nameof(AccessFailedCount), ref accessFailedCount, value); }
    }

    [Browsable(false)]
    public DateTime LockoutEnd
    {
        get { return lockoutEnd; }
        set { SetPropertyValue(nameof(LockoutEnd), ref lockoutEnd, value); }
    }

    // --- GOOGLE DRIVE ENTEGRASYON ALANLARI BAŞLANGICI ---

    private string _googleEmail;
    [RuleRequiredField("Zorunlu_GoogleEmail", DefaultContexts.Save, "Google Drive entegrasyonu için geçerli bir Gmail/Workspace adresi zorunludur!")]
    public string GoogleEmail
    {
        get { return _googleEmail; }
        set { SetPropertyValue(nameof(GoogleEmail), ref _googleEmail, value); }
    }

    // YENİ MİMARİ: Ara Tabloyu Çağırıyoruz
    [Association("User-Permissions"), DevExpress.Xpo.Aggregated]
    [XafDisplayName("Drive Yetkileri")]
    public XPCollection<UserFolderPermission> DrivePermissions
    {
        get { return GetCollection<UserFolderPermission>(nameof(DrivePermissions)); }
    }

    // --- GOOGLE DRIVE ENTEGRASYON ALANLARI SONU ---
    [Association("AppTask-Followers")]
    [XafDisplayName("Takip Edilen Görevler")]
    public XPCollection<AppTask> FollowedTasks => GetCollection<AppTask>(nameof(FollowedTasks));

    [Association("TestEntity-CheckedUsers")]
    public XPCollection<TestEntity> TestEntitiesChecked => GetCollection<TestEntity>(nameof(TestEntitiesChecked));

    [Association("TestEntity-TagUsers")]
    public XPCollection<TestEntity> TestEntitiesTagged => GetCollection<TestEntity>(nameof(TestEntitiesTagged));

    // Bizim yeni eklediğimiz test ilişkisinin karşı tarafı:
    [Association("TestEntity-DropDownUsers")]
    public XPCollection<TestEntity> TestEntitiesDropDown => GetCollection<TestEntity>(nameof(TestEntitiesDropDown));

    [Browsable(false)]
    [NonCloneable]
    [DevExpress.Xpo.Aggregated, Association("User-LoginInfo")]
    public XPCollection<ApplicationUserLoginInfo> LoginInfo
    {
        get { return GetCollection<ApplicationUserLoginInfo>(nameof(LoginInfo)); }
    }

    IEnumerable<ISecurityUserLoginInfo> IOAuthSecurityUser.UserLogins => LoginInfo.OfType<ISecurityUserLoginInfo>();

    ISecurityUserLoginInfo ISecurityUserWithLoginInfo.CreateUserLoginInfo(string loginProviderName, string providerUserKey)
    {
        ApplicationUserLoginInfo result = new ApplicationUserLoginInfo(Session);
        result.LoginProviderName = loginProviderName;
        result.ProviderUserKey = providerUserKey;
        result.User = this;
        return result;
    }
}