using DevExpress.ExpressApp;
using LEADSMAR.BusinessObjects;

namespace LEADSMAR.DatabaseUpdate;

public static class ApprovedDocumentTypeSeed
{
    public static void Run(IObjectSpace os)
    {
        Add(os, "SSP", "Ship Security Plan");
        Add(os, "STABILITY", "Stability Booklet");
        Add(os, "DAMAGE_CTRL", "Damage Control Plan");
        Add(os, "FIRE_CTRL", "Fire Control Plan");
        Add(os, "TRAINING_MANUAL", "Training Manual");
        Add(os, "CARGO_SEC", "Cargo Securing Manual");
        Add(os, "SOPEP", "Shipboard Oil Pollution Emergency Plan");
        Add(os, "GARBAGE_PLAN", "Garbage Management Plan");
        Add(os, "SEEMP", "Ship Energy Efficiency Management Plan");
        Add(os, "EEDI_FILE", "EEDI Technical File");
        Add(os, "NOX_FILE", "NOx Technical File");
        Add(os, "COW_MANUAL", "Crude Oil Washing Manual");
        Add(os, "STS_PLAN", "Ship-to-Ship Operation Plan");
        Add(os, "GRAIN_MANUAL", "Grain Loading Manual");
        Add(os, "BULK_BOOKLET", "Bulk Carrier Booklet");
    }

    private static void Add(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<ApprovedDocumentType>(d => d.Code == code);
        if (item == null)
        {
            item = os.CreateObject<ApprovedDocumentType>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }
}