using System.Collections.Generic;

namespace G_Office.Core.Services;

public class FolderSeedDefinition
{
    public string Name { get; set; }
    public string SystemKey { get; set; }
    public string ParentSystemKey { get; set; }

    public FolderSeedDefinition(string name, string systemKey, string parentSystemKey = "ROOT")
    {
        Name = name;
        SystemKey = systemKey;
        ParentSystemKey = parentSystemKey;
    }
}

public static class FolderSeedRegistry
{
    private static readonly List<FolderSeedDefinition> _seedDefinitions = new();

    static FolderSeedRegistry()
    {
        // CORE Modülünün Varsayılan Sistem Klasörleri
        Register("TEMPLATES", "TEMPLATES", "ROOT");
        Register("DOCUMENTS", "DOCUMENTS", "ROOT");
        Register("EXPORTS", "EXPORTS", "ROOT");
        Register("TEMP", "TEMP", "ROOT");
    }

    public static void Register(string name, string systemKey, string parentSystemKey = "ROOT")
    {
        if (!_seedDefinitions.Exists(x => x.SystemKey == systemKey))
        {
            _seedDefinitions.Add(new FolderSeedDefinition(name, systemKey, parentSystemKey));
        }
    }

    public static IReadOnlyList<FolderSeedDefinition> GetDefinitions() => _seedDefinitions.AsReadOnly();
}