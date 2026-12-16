using DevExpress.ExpressApp;
using LEADSMAR.BusinessObjects;

namespace LEADSMAR.DatabaseUpdate;

public static class EndorsementSeed
{
    public static void Run(IObjectSpace os)
    {
        // ENDORSEMENT_COMP
        AddComp(os, "EndComp", "PANAMA-IST");
        AddComp(os, "EndComp2", "PANAMA-VNC");

        // ENDORSEMENT_TYPE
        AddType(os, "EndCoc", "COC");
        AddType(os, "EndGMDSS", "GMDSS");
        AddType(os, "EndSSO", "SSO");

        // END_EXTRA_SERVICE
        AddExtra(os, "VR", "Verification");
        AddExtra(os, "FA", "Fast Apply");
        AddExtra(os, "DUP", "Duplicate");
        AddExtra(os, "EXT", "Extension");
    }

    private static void AddComp(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<EndorsementComp>(d => d.Code == code);
        if (item == null)
        {
            item = os.CreateObject<EndorsementComp>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }

    private static void AddType(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<EndorsementType>(d => d.Code == code);
        if (item == null)
        {
            item = os.CreateObject<EndorsementType>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }

    private static void AddExtra(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<EndorsementExtra>(d => d.Code == code);
        if (item == null)
        {
            item = os.CreateObject<EndorsementExtra>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }
}