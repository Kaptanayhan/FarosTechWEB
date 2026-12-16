using System;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace CONSULTANCY;

[DefaultClassOptions] // 👈 Sol menüde görünmesini sağlar
[NavigationItem("Danışmanlık Modülü")] // 👈 Sol menüdeki grup adı
public class ConsultancyService : BaseObject
{
    public ConsultancyService(Session session) : base(session) { }

    private string title;
    public string Title
    {
        get => title;
        set => SetPropertyValue(nameof(Title), ref title, value);
    }

    private string clientName;
    public string ClientName
    {
        get => clientName;
        set => SetPropertyValue(nameof(ClientName), ref clientName, value);
    }

    private DateTime serviceDate = DateTime.Now;
    public DateTime ServiceDate
    {
        get => serviceDate;
        set => SetPropertyValue(nameof(ServiceDate), ref serviceDate, value);
    }

    private decimal fee;
    public decimal Fee
    {
        get => fee;
        set => SetPropertyValue(nameof(Fee), ref fee, value);
    }
}