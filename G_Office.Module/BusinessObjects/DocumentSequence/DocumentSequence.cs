using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Utils;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace G_Office.Core
{
    [DefaultClassOptions]
    [NavigationItem("Ayarlar")]
    [XafDisplayName("Document Sequence (Numaratörler)")]
    [DefaultProperty(nameof(SequenceName))]
    [RuleCriteria("Sequence_UniqueType", DefaultContexts.Save,
        "Not [<DocumentSequence>][TargetType = ^.TargetType and Oid != ^.Oid]",
        CustomMessageTemplate = "Bu tablo için zaten bir numaratör tanımı var! Lütfen mevcut kaydı düzenleyiniz.",
        ResultType = ValidationResultType.Error)]
    public class DocumentSequence : CoreEntity
    {
        public DocumentSequence(Session session) : base(session) { }

        // ==========================================
        // 1. TANIM & HEDEF TABLO SEÇİMİ
        // ==========================================
        private string _sequenceName;
        [XafDisplayName("Numaratör Tanım Adı (Örn: Fatura Numaratörü)")]
        [RuleRequiredField]
        public string SequenceName
        {
            get => _sequenceName;
            set => SetPropertyValue(nameof(SequenceName), ref _sequenceName, value);
        }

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
                if (!IsLoading && !IsSaving)
                {
                    TargetProperty = null;
                    DynamicPrefixField = null;
                    DynamicSuffixField = null;
                }
                OnChanged(nameof(AvailableFields));
                OnChanged(nameof(SelectedField));
                OnChanged(nameof(SelectedDynamicPrefix));
                OnChanged(nameof(SelectedDynamicSuffix));
                OnChanged(nameof(SelectedType));
            }
        }

        [Browsable(false)]
        public IList<TypeItem> AvailableTypes => XafMetadataHelper.GetAvailableEntities();

        [Browsable(false)]
        public IList<PropertyItem> AvailableFields => XafMetadataHelper.GetFilteredFields(TargetType);

        // ==========================================
        // 2. NUMARANIN YAZILACAĞI KOLON
        // ==========================================
        private string _targetProperty;
        [Browsable(false)]
        public string TargetProperty
        {
            get => _targetProperty;
            set => SetPropertyValue(nameof(TargetProperty), ref _targetProperty, value);
        }

        [NonPersistent, DataSourceProperty(nameof(AvailableFields)), ImmediatePostData]
        [XafDisplayName("Numaranın Yazılacağı Kolon (NO)")]
        public PropertyItem SelectedField
        {
            get => !string.IsNullOrEmpty(TargetProperty) ? AvailableFields.FirstOrDefault(x => x.FieldName == TargetProperty) : null;
            set { TargetProperty = value?.FieldName; OnChanged(nameof(SelectedField)); }
        }

        // ==========================================
        // 3. SAYAC & FORMAT AYARLARI
        // ==========================================
        private int _currentNumber;
        [XafDisplayName("Sıradaki Numara")]
        public int CurrentNumber
        {
            get => _currentNumber;
            set => SetPropertyValue(nameof(CurrentNumber), ref _currentNumber, value);
        }

        private bool _includeYear;
        [XafDisplayName("Yıl Dahil Edilsin mi?")]
        public bool IncludeYear
        {
            get => _includeYear;
            set => SetPropertyValue(nameof(IncludeYear), ref _includeYear, value);
        }

        private string _prefixTemplate;
        [XafDisplayName("Sabit Önek (Örn: DOC/SHP)")]
        public string PrefixTemplate
        {
            get => _prefixTemplate;
            set => SetPropertyValue(nameof(PrefixTemplate), ref _prefixTemplate, value);
        }

        private string _suffixTemplate;
        [XafDisplayName("Sabit Sonek")]
        public string SuffixTemplate
        {
            get => _suffixTemplate;
            set => SetPropertyValue(nameof(SuffixTemplate), ref _suffixTemplate, value);
        }

        private bool _wrapSuffixInParentheses;
        [XafDisplayName("Sonek Parantez İçinde Olsun mu? (DRAFT)")]
        [ToolTip("İşaretlenirse Suffix değeri varsa VIP-2026-00001-(DRAFT) şeklinde basılır.")]
        public bool WrapSuffixInParentheses
        {
            get => _wrapSuffixInParentheses;
            set => SetPropertyValue(nameof(WrapSuffixInParentheses), ref _wrapSuffixInParentheses, value);
        }

        // ==========================================
        // 4. DİNAMİK ÖNEK & SONEK KOLONLARI
        // ==========================================
        private string _dynamicPrefixField;
        [Browsable(false)]
        public string DynamicPrefixField
        {
            get => _dynamicPrefixField;
            set => SetPropertyValue(nameof(DynamicPrefixField), ref _dynamicPrefixField, value);
        }

        [NonPersistent, DataSourceProperty(nameof(AvailableFields)), ImmediatePostData]
        [XafDisplayName("Dinamik Önek Kolonu (Prefix - Opsiyonel)")]
        public PropertyItem SelectedDynamicPrefix
        {
            get => !string.IsNullOrEmpty(DynamicPrefixField) ? AvailableFields.FirstOrDefault(x => x.FieldName == DynamicPrefixField) : null;
            set { DynamicPrefixField = value?.FieldName; OnChanged(nameof(SelectedDynamicPrefix)); }
        }

        private string _dynamicSuffixField;
        [Browsable(false)]
        public string DynamicSuffixField
        {
            get => _dynamicSuffixField;
            set => SetPropertyValue(nameof(DynamicSuffixField), ref _dynamicSuffixField, value);
        }

        [NonPersistent, DataSourceProperty(nameof(AvailableFields)), ImmediatePostData]
        [XafDisplayName("Dinamik Sonek Kolonu (Suffix - Opsiyonel)")]
        public PropertyItem SelectedDynamicSuffix
        {
            get => !string.IsNullOrEmpty(DynamicSuffixField) ? AvailableFields.FirstOrDefault(x => x.FieldName == DynamicSuffixField) : null;
            set { DynamicSuffixField = value?.FieldName; OnChanged(nameof(SelectedDynamicSuffix)); }
        }

        private SecurityHashLength _securityHashLength;
        [XafDisplayName("Güvenlik Kodu Uzunluğu")]
        public SecurityHashLength SecurityHashLength
        {
            get => _securityHashLength;
            set => SetPropertyValue(nameof(SecurityHashLength), ref _securityHashLength, value);
        }

        public override void AfterConstruction()
        {
            base.AfterConstruction();
            CurrentNumber = 1;
            IncludeYear = true;
            WrapSuffixInParentheses = true;
        }
    }
}