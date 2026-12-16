using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;

using DevExpress.Xpo;
using G_Office.Core;

[HostAdminOnly]
public class ModuleDefinition : BaseObject
{
    public ModuleDefinition(Session session) : base(session) { }

    private string moduleCode;
    [Size(100)]
    public string ModuleCode
    {
        get => moduleCode;
        set => SetPropertyValue(nameof(ModuleCode), ref moduleCode, value);
    }

    private string name;
    [Size(255)]
    public string Name
    {
        get => name;
        set => SetPropertyValue(nameof(Name), ref name, value);
    }

    private string description;
    [Size(SizeAttribute.Unlimited)]
    public string Description
    {
        get => description;
        set => SetPropertyValue(nameof(Description), ref description, value);
    }
}