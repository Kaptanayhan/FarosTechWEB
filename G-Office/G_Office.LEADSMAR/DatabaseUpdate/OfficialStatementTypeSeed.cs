using DevExpress.ExpressApp;
using LEADSMAR.BusinessObjects;

namespace LEADSMAR.DatabaseUpdate;

public static class OfficialStatementTypeSeed
{
    public static void Run(IObjectSpace os)
    {
        Add(os, "CONFIRMATION", "Confirmation Letter");
        Add(os, "STATEMENT_COMPLIANCE", "Statement of Compliance");
        Add(os, "EXEMPTION_LETTER", "Exemption Letter");
        Add(os, "NO_OBJECTION", "Letter of No Objection");
        Add(os, "PERMIT", "Permit to Operate");
        Add(os, "SHORT_TERM", "Short Term Statement");
    }

    private static void Add(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<OfficialStatementType>(d => d.Code == code);
        if (item == null)
        {
            item = os.CreateObject<OfficialStatementType>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }
}