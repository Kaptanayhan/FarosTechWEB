using DevExpress.ExpressApp;
using LEADSMAR.BusinessObjects;

namespace LEADSMAR.DatabaseUpdate;

public static class CertificateTypeSeed
{
    public static void Run(IObjectSpace os)
    {
        Add(os, "INT_TONNAGE", "International Tonnage Certificate");
        Add(os, "LOAD_LINE", "International Load Line Certificate");
        Add(os, "LOAD_LINE_EXEMPT", "International Load Line Exemption Certificate");
        Add(os, "DOC_ISM", "Document of Compliance (ISM)");
        Add(os, "SMC", "Safety Management Certificate");
        Add(os, "ISSC", "International Ship Security Certificate");
        Add(os, "EXEMPTION", "Exemption Certificate");
        Add(os, "IOPP", "International Oil Pollution Prevention Certificate");
        Add(os, "ISPP", "International Sewage Pollution Prevention Certificate");
        Add(os, "IAPP", "International Air Pollution Prevention Certificate");
        Add(os, "AFS", "International Anti-Fouling System Certificate");
        Add(os, "IEEC", "International Energy Efficiency Certificate");
        Add(os, "PSSC", "Passenger Ship Safety Certificate");
        Add(os, "STP", "Special Trade Passenger Ship Safety Certificate");
        Add(os, "CSSEC", "Cargo Ship Safety Equipment Certificate");
        Add(os, "CSSCC", "Cargo Ship Safety Construction Certificate");
        Add(os, "CSSRC", "Cargo Ship Safety Radio Certificate");
        Add(os, "CSSC", "Cargo Ship Safety Certificate");
        Add(os, "CLC69", "Certificate of Insurance for Oil Pollution Damage (CLC 1969)");
        Add(os, "CLC92", "Certificate of Insurance for Oil Pollution Damage (CLC 1992)");
        Add(os, "BUNKER", "Certificate of Insurance for Bunker Oil Pollution Damage");
        Add(os, "NLS", "International Pollution Prevention Certificate for NLS");
        Add(os, "BCH", "Certificate of Fitness (BCH)");
        Add(os, "IBC", "International Certificate of Fitness (IBC)");
        Add(os, "GC", "Certificate of Fitness (GC)");
        Add(os, "IGC", "International Certificate of Fitness (IGC)");
        Add(os, "INF", "International Certificate of Fitness for INF Cargo");
        Add(os, "DG_DOC", "Document of Compliance for Dangerous Goods");
        Add(os, "SPS", "Special Purpose Ship Safety Certificate");
        Add(os, "MODU", "Mobile Offshore Drilling Unit Safety Certificate");
        Add(os, "DSC", "Dynamically Supported Craft Certificate");
        Add(os, "OSV_FIT", "Certificate of Fitness for Offshore Support Vessels");
        Add(os, "DIVING", "Diving System Safety Certificate");
        Add(os, "WIG", "WIG Craft Safety Certificate");
        Add(os, "HSC", "High-Speed Craft Safety Certificate");
        Add(os, "NUCLEAR", "Nuclear Ship Safety Certificate");
    }

    private static void Add(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<CertificateType>(d => d.Code == code);
        if (item == null)
        {
            item = os.CreateObject<CertificateType>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }
}