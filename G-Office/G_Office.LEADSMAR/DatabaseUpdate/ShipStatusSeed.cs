using DevExpress.ExpressApp;
using LEADSMAR.BusinessObjects;

namespace LEADSMAR.DatabaseUpdate;

public static class ShipStatusSeed
{
    public static void Run(IObjectSpace os)
    {
        Add(os, "ACTIVE", "Active");
        Add(os, "IN_OP", "In Operation");
        Add(os, "LAIDUP", "Laid Up");
        Add(os, "DRYDOCK", "In Dry Dock");
        Add(os, "UNDER_CONST", "Under Construction");
        Add(os, "DELIVERED", "Delivered");
        Add(os, "SOLD", "Sold");
        Add(os, "SCRAPPED", "Scrapped");
        Add(os, "DETENTION", "Under Detention");
        Add(os, "SUSPENDED", "Suspended");
        Add(os, "INACTIVE", "Inactive");
    }

    private static void Add(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<ShipStatus>(d => d.Code == code);
        if (item == null)
        {
            item = os.CreateObject<ShipStatus>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }
}