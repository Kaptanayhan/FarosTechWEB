using DevExpress.ExpressApp;
using DevExpress.ExpressApp.SystemModule; // 👈 NewItemRowPosition için gerekli
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using G_Office.Core.Attributes;

namespace G_Office.Core;

[NonPersistent]
[NewItemBehavior(NewItemMode.Inline)]
// 🌟 İŞTE KİLİT NOKTA: XAF'a türeyen tüm sınıflar için Inline Edit ve NewItemRow emri verir
[DefaultListViewOptions(MasterDetailMode.ListViewOnly, allowEdit: true, newItemRowPosition: NewItemRowPosition.Top)]
public abstract class DictionaryBase : BaseObject
{
    protected DictionaryBase(Session session) : base(session) { }

    private string _code;
    [RuleRequiredField]
    [Indexed(Unique = true)]
    public string Code
    {
        get => _code;
        set => SetPropertyValue(nameof(Code), ref _code, value);
    }

    private string _name;
    [RuleRequiredField]
    public string Name
    {
        get => _name;
        set => SetPropertyValue(nameof(Name), ref _name, value);
    }

    private bool _isSystem;
    public bool IsSystem
    {
        get => _isSystem;
        set => SetPropertyValue(nameof(IsSystem), ref _isSystem, value);
    }

    private bool _isActive = true;
    public bool IsActive
    {
        get => _isActive;
        set => SetPropertyValue(nameof(IsActive), ref _isActive, value);
    }
}