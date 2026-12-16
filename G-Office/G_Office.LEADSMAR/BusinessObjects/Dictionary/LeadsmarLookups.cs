using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;
using G_Office.Core;

namespace LEADSMAR.BusinessObjects;

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Personel Rütbeleri")]
[DefaultListViewOptions(MasterDetailMode.ListViewOnly, allowEdit: true, newItemRowPosition: NewItemRowPosition.Top)]
public class CrewRank : DictionaryBase
{
    public CrewRank(Session session) : base(session) { }
}

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Görev Seviyeleri")]
[DefaultListViewOptions(MasterDetailMode.ListViewOnly, allowEdit: true, newItemRowPosition: NewItemRowPosition.Top)]
public class DutyLevel : DictionaryBase
{
    public DutyLevel(Session session) : base(session) { }
}

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Endorsement Şirketleri")]
[DefaultListViewOptions(MasterDetailMode.ListViewOnly, allowEdit: true, newItemRowPosition: NewItemRowPosition.Top)]
public class EndorsementComp : DictionaryBase
{
    public EndorsementComp(Session session) : base(session) { }
}

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Endorsement Tipleri")]
[DefaultListViewOptions(MasterDetailMode.ListViewOnly, allowEdit: true, newItemRowPosition: NewItemRowPosition.Top)]
public class EndorsementType : DictionaryBase
{
    public EndorsementType(Session session) : base(session) { }
}

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Endorsement Ek Hizmetler")]
[DefaultListViewOptions(MasterDetailMode.ListViewOnly, allowEdit: true, newItemRowPosition: NewItemRowPosition.Top)]
public class EndorsementExtra : DictionaryBase
{
    public EndorsementExtra(Session session) : base(session) { }
}

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Onaylı Doküman Tipleri")]
[DefaultListViewOptions(MasterDetailMode.ListViewOnly, allowEdit: true, newItemRowPosition: NewItemRowPosition.Top)]
public class ApprovedDocumentType : DictionaryBase
{
    public ApprovedDocumentType(Session session) : base(session) { }
}

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Resmi Beyan Tipleri")]
[DefaultListViewOptions(MasterDetailMode.ListViewOnly, allowEdit: true, newItemRowPosition: NewItemRowPosition.Top)]
public class OfficialStatementType : DictionaryBase
{
    public OfficialStatementType(Session session) : base(session) { }
}

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Gemi Durumları")]
[DefaultListViewOptions(MasterDetailMode.ListViewOnly, allowEdit: true, newItemRowPosition: NewItemRowPosition.Top)]
public class ShipStatus : DictionaryBase
{
    public ShipStatus(Session session) : base(session) { }
}

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Bayraklar")]
[DefaultListViewOptions(MasterDetailMode.ListViewOnly, allowEdit: true, newItemRowPosition: NewItemRowPosition.Top)]
public class Flag : DictionaryBase
{
    public Flag(Session session) : base(session) { }
}

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Gemi Tipleri")]
[DefaultListViewOptions(MasterDetailMode.ListViewOnly, allowEdit: true, newItemRowPosition: NewItemRowPosition.Top)]
public class ShipType : DictionaryBase
{
    public ShipType(Session session) : base(session) { }
}

[NavigationItem("Ayarlar/Tanımlamalar")]
[XafDisplayName("Sertifika Tipleri")]
[DefaultListViewOptions(MasterDetailMode.ListViewOnly, allowEdit: true, newItemRowPosition: NewItemRowPosition.Top)]
public class CertificateType : DictionaryBase
{
    public CertificateType(Session session) : base(session) { }
}