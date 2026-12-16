using DevExpress.ExpressApp;

namespace G_Office.Core.DatabaseUpdate;

public static class TitleSeed
{
    public static void Run(IObjectSpace os)
    {
        Add(os, "MR", "Mr.");
        Add(os, "MRS", "Mrs.");
        Add(os, "MS", "Ms.");
        Add(os, "MISS", "Miss");
        Add(os, "CAPT", "Captain");
        Add(os, "ENG", "Engineer");
    }

    private static void Add(IObjectSpace os, string code, string name)
    {
        var item = os.FirstOrDefault<Title>(t => t.Code == code);
        if (item == null)
        {
            item = os.CreateObject<Title>();
            item.Code = code;
            item.Name = name;
            item.IsSystem = true;
        }
    }
}