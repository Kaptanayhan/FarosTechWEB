using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace CONSULTANCY.BusinessObjects;

[DefaultClassOptions]
public class ConsultancyTestObject : BaseObject
{
    public ConsultancyTestObject(Session session) : base(session) { }

    private string _testName;
    public string TestName
    {
        get => _testName;
        set => SetPropertyValue(nameof(TestName), ref _testName, value);
    }
}