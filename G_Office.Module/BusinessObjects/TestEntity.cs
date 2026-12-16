using DevExpress.CodeParser;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using G_Office.Core.Attributes;
using G_Office.Core.DocsMerge;
using System;

namespace G_Office.Core;
//[NewItemBehavior(NewItemMode.Popup)]
[DefaultClassOptions]
[NavigationItem("Test İşlemleri")]
[XafDisplayName("Test Nesnesi")]
[HasSetting] // EntitySetting ekranında otomatik görünür
[DocumentTemplateEntity("TEST ENTITIY")]
public class TestEntity : CoreEntity
{
    public TestEntity(Session session) : base(session) { }

    // ==========================================
    // 1. NUMARATÖR ALANI (Read-Only Kilitli)
    // ==========================================
    private string _recordNo;
    [XafDisplayName("Kayıt No (Record NO)")]
    [ModelDefault("AllowEdit", "False")]
    [Size(100)]
    public string RecordNo
    {
        get => _recordNo;
        set => SetPropertyValue(nameof(RecordNo), ref _recordNo, value);
    }

    // ==========================================
    // 2. DİĞER ALANLAR (Test Amaçlı)
    // ==========================================
    private string _title;
    [XafDisplayName("1. Başlık (Text)")]
    [RuleRequiredField]
    public string Title
    {
        get => _title;
        set => SetPropertyValue(nameof(Title), ref _title, value);
    }

    private string _category;
    [XafDisplayName("2. Kategori (Prefix Testi İçin)")]
    public string Category
    {
        get => _category;
        set => SetPropertyValue(nameof(Category), ref _category, value);
    }

    private decimal _amount;
    [XafDisplayName("3. Tutar (Decimal)")]
    public decimal Amount
    {
        get => _amount;
        set => SetPropertyValue(nameof(Amount), ref _amount, value);
    }

    private int _quantity;
    [XafDisplayName("4. Miktar (Int)")]
    public int Quantity
    {
        get => _quantity;
        set => SetPropertyValue(nameof(Quantity), ref _quantity, value);
    }

    private DateTime _testDate;
    [XafDisplayName("5. İşlem Tarihi (DateTime)")]
    public DateTime TestDate
    {
        get => _testDate;
        set => SetPropertyValue(nameof(TestDate), ref _testDate, value);
    }

    private bool _isApproved;
    [XafDisplayName("6. Onaylı mı? (Bool)")]
    public bool IsApproved
    {
        get => _isApproved;
        set => SetPropertyValue(nameof(IsApproved), ref _isApproved, value);
    }

    private string _description;
    [XafDisplayName("7. Açıklama (Memo/LongText)")]
    [Size(SizeAttribute.Unlimited)]
    public string Description
    {
        get => _description;
        set => SetPropertyValue(nameof(Description), ref _description, value);
    }

    private string _city;
    [XafDisplayName("8. Şehir (Suffix Testi İçin)")]
    public string City
    {
        get => _city;
        set => SetPropertyValue(nameof(City), ref _city, value);
    }

    private double _discountRate;
    [XafDisplayName("9. İskonto Oranı (Double)")]
    public double DiscountRate
    {
        get => _discountRate;
        set => SetPropertyValue(nameof(DiscountRate), ref _discountRate, value);
    }

    private string _notes;
    [XafDisplayName("10. Özel Notlar (Text)")]
    public string Notes
    {
        get => _notes;
        set => SetPropertyValue(nameof(Notes), ref _notes, value);
    }

    // ✅ SIFIR Category filtresi, %100 Tip-Güvenliği (Type-Safe) ve Intellisense!
    private CompanyType _customerType;
    [XafDisplayName("Müşteri Tipi")]
    [DataSourceCriteria("IsActive = true")] // (Sadece pasifleri gizlemek istersen)
    public CompanyType CustomerType
    {
        get => _customerType;
        set => SetPropertyValue(nameof(CustomerType), ref _customerType, value);
    }

    private int _completionRate;
    [XafDisplayName("Tamamlanma Oranı (%)")]
    //[EditorAlias(ProgressBarPropertyEditor)] // XAF'ın yerleşik Progress Bar Editörü
    public int CompletionRate
    {
        get => _completionRate;
        set => SetPropertyValue(nameof(CompletionRate), ref _completionRate, value);
    }
    // ==========================================
    // 3. ÖZEL EDİTÖR TEST ALANLARI (CUSTOM EDITORS)
    // ==========================================
    
    // 1. CheckedListPropertyEditor Testi (Açık Liste Checkbox)
    [Association("TestEntity-CheckedUsers")]
    [ModelDefault("PropertyEditorType", "CheckedListPropertyEditor")]
    [XafDisplayName("1. CheckedList (Açık Liste)")]
    public XPCollection<ApplicationUser> CheckedUsers => GetCollection<ApplicationUser>(nameof(CheckedUsers));

    // 2. TagBoxPropertyEditor Testi (Etiketli / Rozetli Seçim)
    [Association("TestEntity-TagUsers")]
    [ModelDefault("PropertyEditorType", "TagBoxPropertyEditor")]
    [XafDisplayName("2. TagBox (Etiketli Seçim)")]
    public XPCollection<ApplicationUser> TaggedUsers => GetCollection<ApplicationUser>(nameof(TaggedUsers));

    // 3. DropDownCheckedListPropertyEditor Testi(Açılır Çoklu Seçim Listesi)
[Association("TestEntity-DropDownUsers")]
    [ModelDefault("PropertyEditorType", "EnhancedTagBoxPropertyEditor")]
    [XafDisplayName("3. DropDown CheckedList (Açılır Çoklu Seçim)")]
    public XPCollection<ApplicationUser> DropDownUsers => GetCollection<ApplicationUser>(nameof(DropDownUsers));
    // ==========================================
    // 4. LIFECYCLE
    // ==========================================
    protected override void OnSaving()
    {
        base.OnSaving();
    }

    public override void AfterConstruction()
    {
        base.AfterConstruction();
        TestDate = DateTime.Now;
        IsApproved = true;
    }

}