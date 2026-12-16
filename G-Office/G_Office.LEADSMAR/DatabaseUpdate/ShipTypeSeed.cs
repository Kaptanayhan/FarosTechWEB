using DevExpress.ExpressApp;
using LEADSMAR.BusinessObjects;

namespace LEADSMAR.DatabaseUpdate;

public static class ShipTypeSeed
{
    public static void Run(IObjectSpace os)
    {
        Add(os, "BC", "Bulk Carrier");
        Add(os, "TANK", "Tanker");
        Add(os, "CONT", "Container Ship");
        Add(os, "RORO", "Ro-Ro Vessel");
        Add(os, "MPP", "Multi Purpose Vessel");
        Add(os, "GENC", "General Cargo");
        Add(os, "LPG", "LPG Carrier");
        Add(os, "LNG", "LNG Carrier");
        Add(os, "CHEM", "Chemical Tanker");
        Add(os, "OIL", "Oil Tanker");
        Add(os, "PASS", "Passenger Vessel");
        Add(os, "CRUISE", "Cruise Ship");
        Add(os, "SUPPLY", "Offshore Supply Vessel");
        Add(os, "TUG", "Tug Boat");
        Add(os, "BARGE", "Barge");
        Add(os, "DREDGER", "Dredger");
        Add(os, "REEFER", "Reefer Vessel");
        Add(os, "FERRY", "Ferry");
    }

    private static void Add(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<ShipType>(d => d.Code == code);
        if (item == null)
        {
            item = os.CreateObject<ShipType>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }
}