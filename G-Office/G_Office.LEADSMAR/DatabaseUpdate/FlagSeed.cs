using DevExpress.ExpressApp;
using G_Office.Core;
using LEADSMAR.BusinessObjects;

namespace LEADSMAR.DatabaseUpdate;

public static class FlagSeed
{
    public static void Run(IObjectSpace os)
    {
        string category = LeadsmarCategory.Flag.ToString();

        Add(os, "PA", "Panama");
        Add(os, "LR", "Liberia");
        Add(os, "MH", "Marshall Islands");
        Add(os, "SG", "Singapore");
        Add(os, "HK", "Hong Kong");
        Add(os, "MT", "Malta");
        Add(os, "CY", "Cyprus");
        Add(os, "BS", "Bahamas");
        Add(os, "GR", "Greece");
        Add(os, "TR", "Turkey");
        Add(os, "CN", "China");

        // PARIS MOU BLACK LIST
        Add(os, "CM", "Cameroon");
        Add(os, "TZ", "Tanzania");
        Add(os, "TG", "Togo");
        Add(os, "SL", "Sierra Leone");
        Add(os, "KM", "Comoros");
        Add(os, "GQ", "Equatorial Guinea");
        Add(os, "GW", "Guinea-Bissau");
        Add(os , "MD", "Moldova");
        Add(os, "LY", "Libya");
        Add(os, "SO", "Somalia");
        Add(os, "LB", "Lebanon");
        Add(os, "BY", "Belarus");
        Add(os, "RU", "Russia");
        Add(os, "UA", "Ukraine");
        Add(os, "KH", "Cambodia");
        Add(os, "MN", "Mongolia");
        Add(os, "PW", "Palau");

        // ADDITIONAL RISK
        Add(os,  "ML", "Mali");
        Add(os, "SX", "St. Maarten");
        Add(os,  "ST", "Sao Tome and Principe");
        Add(os,  "GY", "Guyana");
        Add(os, "GN", "Guinea");
    }

    private static void Add(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<Flag>(d => d.Code == code);
        if (item == null)
        {
            item = os.CreateObject<Flag>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }
}