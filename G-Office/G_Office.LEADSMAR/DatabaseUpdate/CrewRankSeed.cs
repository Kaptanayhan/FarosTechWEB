using DevExpress.ExpressApp;
using LEADSMAR.BusinessObjects;

namespace LEADSMAR.DatabaseUpdate;

public static class CrewRankSeed
{
    public static void Run(IObjectSpace os)
    {
        // DECK OFFICERS
        Add(os, "CAPT", "Master / Captain");
        Add(os, "CO", "Chief Officer");
        Add(os, "2O", "Second Officer");
        Add(os, "3O", "Third Officer");

        // ENGINE OFFICERS
        Add(os, "CE", "Chief Engineer");
        Add(os, "1E", "First Engineer");
        Add(os, "2E", "Second Engineer");
        Add(os, "3E", "Third Engineer");

        // ELECTRO-TECHNICAL
        Add(os, "ETO", "Electro-Technical Officer");

        // DECK RATINGS
        Add(os, "BOSUN", "Bosun");
        Add(os, "AB", "Able Seaman");
        Add(os, "OS", "Ordinary Seaman");

        // ENGINE RATINGS
        Add(os, "OILER", "Oiler");
        Add(os, "WIPER", "Wiper");
        Add(os, "FITTER", "Fitter");

        // CATERING
        Add(os, "COOK", "Cook");
        Add(os, "STEWARD", "Steward");
    }

    private static void Add(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<CrewRank>(d => d.Code == code);
        if (item == null)
        {
            item = os.CreateObject<CrewRank>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }
}