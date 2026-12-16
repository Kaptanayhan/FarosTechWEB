using DevExpress.ExpressApp;

namespace G_Office.Core.DatabaseUpdate;

public static class DepartmentSeed
{
    public static void Run(IObjectSpace os)
    {
        Add(os, "ACC", "Accounting");
        Add(os, "OPS", "Operations");
        Add(os, "GM", "General Management");
        Add(os, "MNG", "Management");
        Add(os, "ISM", "ISM & ISPS Department");
        Add(os, "CREW", "Crew Department");
        Add(os, "HSQ", "HSQ Department");
        Add(os, "AGNCY", "Agency Department");
    }

    private static void Add(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<Department>(d => d.Code == code);
        if (item == null)
        {
            item = os.CreateObject<Department>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }
}