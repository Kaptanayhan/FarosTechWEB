using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;
using G_Office.Core;
using G_Office.Core.DocsMerge;
using System;

namespace G_Office.Leadsmar.BusinessObjects;

[DefaultClassOptions]
[NavigationItem("LEADSMAR")]
[XafDisplayName("Gemi Teklifi")]
[DocumentTemplateEntity("LEADSMAR - Gemi Teklifi")] // 🎯 DocsMerge listesinde görünmesi için yeterli
[HasSetting]                                       // 🎯 EntitySettings listesinde görünmesi için
public class ShipOffer : CoreEntity
{
    public ShipOffer(Session session) : base(session) { }

    private string _offerNumber;
    [XafDisplayName("Teklif No")]
    public string OfferNumber
    {
        get => _offerNumber;
        set => SetPropertyValue(nameof(OfferNumber), ref _offerNumber, value);
    }

    private string _shipName;
    [XafDisplayName("Gemi Adı")]
    public string ShipName
    {
        get => _shipName;
        set => SetPropertyValue(nameof(ShipName), ref _shipName, value);
    }

    private string _customerName;
    [XafDisplayName("Müşteri / Cari Adı")]
    public string CustomerName
    {
        get => _customerName;
        set => SetPropertyValue(nameof(CustomerName), ref _customerName, value);
    }

    private DateTime _offerDate = DateTime.Now;
    [XafDisplayName("Teklif Tarihi")]
    public DateTime OfferDate
    {
        get => _offerDate;
        set => SetPropertyValue(nameof(OfferDate), ref _offerDate, value);
    }

    private decimal _totalAmount;
    [XafDisplayName("Toplam Tutar")]
    public decimal TotalAmount
    {
        get => _totalAmount;
        set => SetPropertyValue(nameof(TotalAmount), ref _totalAmount, value);
    }
}