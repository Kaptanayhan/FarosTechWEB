using System.ComponentModel;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;

namespace G_Office.Core;

[DefaultProperty(nameof(Folder))]
[XafDisplayName("Klasör Yetkisi")]
public class UserFolderPermission : CoreEntity
{
    public UserFolderPermission(Session session) : base(session) { }

    private ApplicationUser _user;
    [Association("User-Permissions")]
    [XafDisplayName("Kullanıcı")] // 🎯 FIX: [Browsable(false)] kaldırıldı. Artık yetki tablosunda kullanıcı adı görünür!
    public ApplicationUser User
    {
        get => _user;
        set => SetPropertyValue(nameof(User), ref _user, value);
    }

    private GoogleFolders _folder;
    [Association("Folder-UserPermissions")]
    [XafDisplayName("Klasör")] // 🎯 FIX: Esnek kullanım için DataSourceCriteria kısıtlaması kaldırıldı.
    public GoogleFolders Folder
    {
        get => _folder;
        set => SetPropertyValue(nameof(Folder), ref _folder, value);
    }

    private DrivePermissionRole _role;
    [XafDisplayName("Yetki Rolü")]
    public DrivePermissionRole Role
    {
        get => _role;
        set => SetPropertyValue(nameof(Role), ref _role, value);
    }
}