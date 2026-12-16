using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Utils;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using System;
using System.ComponentModel;
using System.Linq;
using AggregatedAttribute = DevExpress.Xpo.AggregatedAttribute;

namespace G_Office.Core;

[DefaultClassOptions]
[NavigationItem("İş Takibi")]
[XafDisplayName("İş / Görev Takibi")]
[HasSetting] // EntitySetting ekranında otomatik görünür
[DefaultProperty(nameof(Subject))]

// Gizli / Kişisel Not filtresi için UI kontrolleri
[Appearance("PrivateTaskHighlight", Criteria = "IsPrivate = true", TargetItems = "Subject", FontColor = "Purple")]
public class AppTask : CoreEntity
{
    public AppTask(Session session) : base(session) { }

    protected override string GetPrefix() => "TSK";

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
    // 1. TEMEL BİLGİLER
    // ==========================================
    private string _subject;
    [XafDisplayName("İş Başlığı")]
    [RuleRequiredField]
    [Size(200)]
    public string Subject
    {
        get => _subject;
        set => SetPropertyValue(nameof(Subject), ref _subject, value);
    }

    private string _description;
    [XafDisplayName("Detay / Açıklama")]
    [Size(SizeAttribute.Unlimited)]
    public string Description
    {
        get => _description;
        set => SetPropertyValue(nameof(Description), ref _description, value);
    }

    private AppTaskStatus _status;
    [XafDisplayName("Durum / Etap")]
    public AppTaskStatus Status
    {
        get => _status;
        set => SetPropertyValue(nameof(Status), ref _status, value);
    }

    private AppTaskPriority _priority;
    [XafDisplayName("Öncelik")]
    public AppTaskPriority Priority
    {
        get => _priority;
        set => SetPropertyValue(nameof(Priority), ref _priority, value);
    }

    // ==========================================
    // 2. KULLANICI & SORUMLULUKLAR
    // ==========================================

    [Association("AppTask-Followers")]
    [ModelDefault("PropertyEditorType", "TagBoxPropertyEditor")]
    [XafDisplayName("Takip Eden Kullanıcılar")]
    public XPCollection<ApplicationUser> Followers => GetCollection<ApplicationUser>(nameof(Followers));

    private bool _isPrivate;
    [XafDisplayName("Özel / Kişisel Not mu?")]
    [ToolTip("İşaretlenirse bu görevi sadece oluşturan kişi görebilir.")]
    public bool IsPrivate
    {
        get => _isPrivate;
        set => SetPropertyValue(nameof(IsPrivate), ref _isPrivate, value);
    }

    // ==========================================
    // 3. ZAMANLAMA & TEKRARLAMA (RECURRENCE)
    // ==========================================
    private DateTime? _startDate;
    [XafDisplayName("Başlangıç Tarihi")]
    public DateTime? StartDate
    {
        get => _startDate;
        set => SetPropertyValue(nameof(StartDate), ref _startDate, value);
    }

    private DateTime? _dueDate;
    [XafDisplayName("Bitiş Tarihi (Süre)")]
    public DateTime? DueDate
    {
        get => _dueDate;
        set => SetPropertyValue(nameof(DueDate), ref _dueDate, value);
    }

    private bool _isRecurring;
    [ImmediatePostData]
    [XafDisplayName("Tekrarlayan İş mi?")]
    public bool IsRecurring
    {
        get => _isRecurring;
        set => SetPropertyValue(nameof(IsRecurring), ref _isRecurring, value);
    }

    private TaskRecurrenceType? _recurrenceType;
    [Appearance("HideRecurrenceType", Criteria = "!IsRecurring", Visibility = ViewItemVisibility.Hide)]
    [XafDisplayName("Tekrarlama Periyodu")]
    public TaskRecurrenceType? RecurrenceType
    {
        get => _recurrenceType;
        set => SetPropertyValue(nameof(RecurrenceType), ref _recurrenceType, value);
    }

    // ==========================================
    // 4. EVRENSEL BAĞ (WEAK REFERENCE / TARGET OBJECT)
    // ==========================================
    private Type _targetObjectType;
    [Browsable(false)]
    [ValueConverter(typeof(TypeToStringConverter))]
    public Type TargetObjectType
    {
        get => _targetObjectType;
        set => SetPropertyValue(nameof(TargetObjectType), ref _targetObjectType, value);
    }

    private Guid _targetObjectGuid;
    [Browsable(false)]
    public Guid TargetObjectGuid
    {
        get => _targetObjectGuid;
        set => SetPropertyValue(nameof(TargetObjectGuid), ref _targetObjectGuid, value);
    }

    private string _targetObjectTitle;
    [XafDisplayName("Bağlı Olduğu Kayıt")]
    [ModelDefault("AllowEdit", "False")]
    public string TargetObjectTitle
    {
        get => _targetObjectTitle;
        set => SetPropertyValue(nameof(TargetObjectTitle), ref _targetObjectTitle, value);
    }

    // ==========================================
    // 5. ALT GÖREVLER (CHECKLIST / TODO)
    // ==========================================
    [Association("AppTask-AppSubTasks"), Aggregated]
    [XafDisplayName("Alt Görevler / Kontrol Adımları")]
    public XPCollection<AppSubTask> SubTasks => GetCollection<AppSubTask>(nameof(SubTasks));

    // ==========================================
    // 6. DİNAMİK HESAPLANAN PROGRESS BAR
    // ==========================================
    // ==========================================
    // DİNAMİK PROGRESS BAR (SAF XPO MODELİ)
    // ==========================================
    private int _completionRate;
    [XafDisplayName("Tamamlanma Oranı (%)")]
    [EditorAlias(EditorAliases.ProgressBarPropertyEditor)]
    [ModelDefault("AllowEdit", "False")]
    public int CompletionRate
    {
        get => _completionRate;
        set => SetPropertyValue(nameof(CompletionRate), ref _completionRate, value);
    }

    // Alt görevler değiştikçe çağrılan XPO metodu
    public void UpdateCompletionRate()
    {
        if (SubTasks == null || SubTasks.Count == 0)
        {
            CompletionRate = 0;
            return;
        }

        int completedCount = SubTasks.Count(x => x.IsCompleted);
        int newRate = (int)Math.Round((double)completedCount / SubTasks.Count * 100);

        // SetPropertyValue çalıştığı an XPO Ana Nesneyi 'Değişti' işaretler -> KAYDET BUTONU ANINDA YANAR!
        CompletionRate = newRate;
    }
    public override void AfterConstruction()
    {
        base.AfterConstruction();
        Status = AppTaskStatus.Waiting;
        Priority = AppTaskPriority.Normal;
        StartDate = DateTime.Now;
    }
    // ==========================================
    // OTOMATİK NUMARA ATAMA (SAVE ANINDA)
    // ==========================================
    protected override void OnSaving()
    {
        base.OnSaving();

    }
}