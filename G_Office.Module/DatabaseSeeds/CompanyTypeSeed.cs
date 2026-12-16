using DevExpress.ExpressApp;

namespace G_Office.Core.DatabaseUpdate;

public static class CompanyTypeSeed
{
    public static void Run(IObjectSpace os)
    {
        Add(os, "MAIN", "Main Company");
        Add(os, "MNG", "Management Company");
        Add(os, "OWN", "Owner Company");
        Add(os, "INVC", "Invoicing Company");
        Add(os, "ISM", "ISM & ISPS Company");
    }

    private static void Add(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<CompanyType>(c => c.Code == code);
        if (item == null)
        {
            item = os.CreateObject<CompanyType>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }
}