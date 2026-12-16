using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using System;

namespace G_Office.Core
{
    [DomainComponent]
    [XafDisplayName("Razor Bileşen Seçimi")]
    public class RazorComponentSelection
    {
        [XafDisplayName("Bileşen Adı / Kodu")]
        public string ComponentName { get; set; }

        [XafDisplayName("Görünür Adı")]
        public string DisplayName { get; set; }

        [XafDisplayName("Açıklama")]
        public string Description { get; set; }

        [XafDisplayName("Kategori")]
        public string Category { get; set; }
    }
}