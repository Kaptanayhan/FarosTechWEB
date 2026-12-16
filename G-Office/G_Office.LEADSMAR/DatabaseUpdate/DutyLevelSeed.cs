using DevExpress.ExpressApp;
using LEADSMAR.BusinessObjects;

namespace LEADSMAR.DatabaseUpdate;

public static class DutyLevelSeed
{
    public static void Run(IObjectSpace os)
    {
        Add(os, "OFFICER", "Officer");
        Add(os, "RATING", "Rating");
        Add(os, "CATERING", "Catering");
        Add(os, "OTHER", "Other");
    }

    private static void Add(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<DutyLevel>(d => d.Code == code);
        if (item == null)
        {
            item = os.CreateObject<DutyLevel>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }
}