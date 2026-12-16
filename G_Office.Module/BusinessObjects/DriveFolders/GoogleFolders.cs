using System.ComponentModel;
using DevExpress.Drawing;
using DevExpress.ExpressApp.ConditionalAppearance; // 👈 Eklendi
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Base.General;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;

namespace G_Office.Core;

[DefaultClassOptions]
[NavigationItem("Dosya Yönetimi")]
[DefaultProperty(nameof(Name))]
[XafDisplayName("Google Klasör Ağacı")]

// 🎯 SİSTEM KLASÖRÜ KİLİTLERİ: IsSystemFolder = true ise bu alanlar kilitlenir!
// 🎯 DOĞRU PARAMETRELER: Criteria ve TargetItems
[Appearance("LockSystemFolderFields",
    Criteria = "IsSystemFolder = true",
    TargetItems = "Name, SystemKey, GoogleDriveFolderId, ParentGoogleDriveFolderId, ParentFolder, IsSystemFolder",
    Enabled = false)]
public class GoogleFolders : CoreEntity, ITreeNode, ITreeNodeImageProvider
{
    public GoogleFolders(Session session) : base(session) { }

    private string _name;
    [Size(255)]
    [RuleRequiredField]
    [XafDisplayName("Klasör Adı")]
    public string Name
    {
        get => _name;
        set => SetPropertyValue(nameof(Name), ref _name, value);
    }

    private string _googleDriveFolderId;
    [Size(100)]
    [XafDisplayName("Google Drive ID")]
    public string GoogleDriveFolderId
    {
        get => _googleDriveFolderId;
        set => SetPropertyValue(nameof(GoogleDriveFolderId), ref _googleDriveFolderId, value);
    }

    private string _parentGoogleDriveFolderId;
    [Size(100)]
    [XafDisplayName("Üst Klasör Google ID")]
    public string ParentGoogleDriveFolderId
    {
        get => _parentGoogleDriveFolderId;
        set => SetPropertyValue(nameof(ParentGoogleDriveFolderId), ref _parentGoogleDriveFolderId, value);
    }

    private string _fullPath;
    [Size(500)]
    [XafDisplayName("Klasör Yolu (FullPath)")]
    public string FullPath
    {
        get => _fullPath;
        set => SetPropertyValue(nameof(FullPath), ref _fullPath, value);
    }

    private string _systemKey;
    [Size(100)]
    [XafDisplayName("Sistem Anahtarı (SystemKey)")]
    public string SystemKey
    {
        get => _systemKey;
        set => SetPropertyValue(nameof(SystemKey), ref _systemKey, value);
    }

    private bool _isSystemFolder;
    [XafDisplayName("Sistem Klasörü mü?")]
    public bool IsSystemFolder
    {
        get => _isSystemFolder;
        set => SetPropertyValue(nameof(IsSystemFolder), ref _isSystemFolder, value);
    }

    private GoogleFolders _parentFolder;
    [Association("Folder-SubFolders")]
    [XafDisplayName("Üst Klasör")]
    public GoogleFolders ParentFolder
    {
        get => _parentFolder;
        set
        {
            if (SetPropertyValue(nameof(ParentFolder), ref _parentFolder, value) && !IsLoading)
            {
                ParentGoogleDriveFolderId = value?.GoogleDriveFolderId;
                UpdateFullPath();
            }
        }
    }

    [Association("Folder-SubFolders")]
    [XafDisplayName("Alt Klasörler")]
    public XPCollection<GoogleFolders> SubFolders => GetCollection<GoogleFolders>(nameof(SubFolders));

    // 🎯 Kullanıcı yetkileri serbestçe düzenlenebilir kalır
    [Association("Folder-UserPermissions")]
    [XafDisplayName("Kullanıcı Yetkileri")]
    public XPCollection<UserFolderPermission> UserPermissions => GetCollection<UserFolderPermission>(nameof(UserPermissions));

    public void UpdateFullPath()
    {
        if (ParentFolder != null)
        {
            FullPath = $"{ParentFolder.FullPath}/{Name}".Replace("//", "/");
        }
        else
        {
            FullPath = $"/{Name}";
        }
    }

    protected override void OnSaving()
    {
        base.OnSaving();
        UpdateFullPath();
    }

    #region ITreeNode Members
    IBindingList ITreeNode.Children => SubFolders;
    ITreeNode ITreeNode.Parent => ParentFolder;
    string ITreeNode.Name => Name;
    #endregion

    #region ITreeNodeImageProvider Members
    public DXImage GetImage(out string imageName)
    {
        imageName = IsSystemFolder ? "BO_Category" : "BO_Folder";
        return null;
    }
    #endregion
}