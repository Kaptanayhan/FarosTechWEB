using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;
using G_Office.Core;

namespace G_Office.Core.DocsMerge;

[DefaultClassOptions]
[NavigationItem("Doküman Yönetimi")]
[XafDisplayName("Drive Şablon Dosyaları")]
public class DriveTemplatesFiles : CoreEntity
{
    public DriveTemplatesFiles(Session session) : base(session) { }

    private string _googleFileId;
    [Size(255)]
    [XafDisplayName("Google Dosya ID")]
    public string GoogleFileId
    {
        get => _googleFileId;
        set => SetPropertyValue(nameof(GoogleFileId), ref _googleFileId, value);
    }

    private string _fileName;
    [Size(255)]
    [XafDisplayName("Dosya Adı")]
    public string FileName
    {
        get => _fileName;
        set => SetPropertyValue(nameof(FileName), ref _fileName, value);
    }

    private string _folderName;
    [Size(255)]
    [XafDisplayName("Klasör Adı")]
    public string FolderName
    {
        get => _folderName;
        set => SetPropertyValue(nameof(FolderName), ref _folderName, value);
    }

    private string _folderId;
    [Size(255)]
    [XafDisplayName("Klasör ID")]
    public string FolderId
    {
        get => _folderId;
        set => SetPropertyValue(nameof(FolderId), ref _folderId, value);
    }

    private bool _isActive = true;
    [XafDisplayName("Aktif mi?")]
    public bool IsActive
    {
        get => _isActive;
        set => SetPropertyValue(nameof(IsActive), ref _isActive, value);
    }
}