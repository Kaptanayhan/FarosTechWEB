using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Utils;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;

namespace G_Office.Core;

[DefaultClassOptions]
[NavigationItem("Ayarlar")]
[XafDisplayName("Nesne & Sistem Ayarları")]
[RuleCriteria("EntitySetting_UniqueType", DefaultContexts.Save,
    "Not [<EntitySetting>][TargetType = ^.TargetType and Oid != ^.Oid]",
    CustomMessageTemplate = "Bu tablo için zaten bir ayar kaydı var! Mevcut kaydı düzenleyiniz.",
    ResultType = ValidationResultType.Error)]

// --- CONDITIONAL APPEARANCE (SADECE İLGİLİ ALANLARI GÖSTER) ---
[Appearance("HideNumberingGroup", Criteria = "!EnableAutoNumbering", TargetItems = "DocumentSequence", Visibility = ViewItemVisibility.Hide)]
[Appearance("HideDriveGroup", Criteria = "!EnableGoogleDrive", TargetItems = "DefaultGoogleFolder", Visibility = ViewItemVisibility.Hide)]
[Appearance("HideDynamicContentGroup", Criteria = "!HasDynamicContent", TargetItems = "MappedRazorComponent", Visibility = ViewItemVisibility.Hide)]
public class EntitySetting : CoreEntity
{
    public EntitySetting(Session session) : base(session) { }

    // ==========================================
    // 1. HEDEF TABLO SEÇİMİ
    // ==========================================
    private Type _targetType;
    [Indexed(Unique = true)]
    [Browsable(false), ValueConverter(typeof(TypeToStringConverter))]
    public Type TargetType
    {
        get => _targetType;
        set => SetPropertyValue(nameof(TargetType), ref _targetType, value);
    }

    [NonPersistent, DataSourceProperty(nameof(AvailableTypes)), ImmediatePostData]
    [XafDisplayName("Hedef Tablo (Entity)")]
    public TypeItem SelectedType
    {
        get => TargetType != null ? AvailableTypes.FirstOrDefault(x => x.TypeValue == TargetType) : null;
        set
        {
            TargetType = value?.TypeValue;
            OnChanged(nameof(SelectedType));
        }
    }

    [Browsable(false)]
    public IList<TypeItem> AvailableTypes => XafMetadataHelper.GetAvailableEntities();

    // ==========================================
    // 2. OTOMATİK NUMARATÖR (SEQUENCE) ENTEGRASYONU
    // ==========================================
    private bool _enableAutoNumbering;
    [ImmediatePostData]
    [XafDisplayName("Otomatik Numaratör Kullanılsın mı?")]
    public bool EnableAutoNumbering
    {
        get => _enableAutoNumbering;
        set => SetPropertyValue(nameof(EnableAutoNumbering), ref _enableAutoNumbering, value);
    }

    private DocumentSequence _documentSequence;
    [XafDisplayName("Numaratör Şablonu")]
    [DataSourceCriteria("TargetType = '@This.TargetType'")]
    public DocumentSequence DocumentSequence
    {
        get => _documentSequence;
        set => SetPropertyValue(nameof(DocumentSequence), ref _documentSequence, value);
    }

    // ==========================================
    // 3. GOOGLE DRIVE ENTEGRASYONU
    // ==========================================
    private bool _enableGoogleDrive;
    [ImmediatePostData]
    [XafDisplayName("Google Drive Entegrasyonu Olsun mu?")]
    public bool EnableGoogleDrive
    {
        get => _enableGoogleDrive;
        set => SetPropertyValue(nameof(EnableGoogleDrive), ref _enableGoogleDrive, value);
    }

    private GoogleFolders _defaultGoogleFolder;
    [XafDisplayName("Varsayılan Google Drive Klasörü")]
    public GoogleFolders DefaultGoogleFolder
    {
        get => _defaultGoogleFolder;
        set => SetPropertyValue(nameof(DefaultGoogleFolder), ref _defaultGoogleFolder, value);
    }

    // ==========================================
    // 4. İŞ TAKİBİ (TASK TRACKING) ENTEGRASYONU
    // ==========================================
    private bool _enableTaskTracking;
    [XafDisplayName("İş Takibi (Task) Yapılabilsin mi?")]
    public bool EnableTaskTracking
    {
        get => _enableTaskTracking;
        set => SetPropertyValue(nameof(EnableTaskTracking), ref _enableTaskTracking, value);
    }

    // ==========================================
    // 5. DİNAMİK İÇERİK & RAZOR MAPPER
    // ==========================================
    private bool _hasDynamicContent;
    [ImmediatePostData]
    [XafDisplayName("Dinamik İçerik (Custom UI) Kullanılsın mı?")]
    public bool HasDynamicContent
    {
        get => _hasDynamicContent;
        set => SetPropertyValue(nameof(HasDynamicContent), ref _hasDynamicContent, value);
    }

    private string _mappedRazorComponent;
    [XafDisplayName("Eşleşen Razor Bileşeni")]
    [ModelDefault("AllowEdit", "False")]
    [ToolTip("Bu nesne için ekranda render edilecek özel Blazor bileşeni.")]
    public string MappedRazorComponent
    {
        get => _mappedRazorComponent;
        set => SetPropertyValue(nameof(MappedRazorComponent), ref _mappedRazorComponent, value);
    }
}