using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;

namespace G_Office.Core;

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Unvanlar")]
public class Title : DictionaryBase
{
    public Title(Session session) : base(session) { }
}

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Departmanlar")]
public class Department : DictionaryBase
{
    public Department(Session session) : base(session) { }
}

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Şirket Tipleri")]
public class CompanyType : DictionaryBase
{
    public CompanyType(Session session) : base(session) { }
}