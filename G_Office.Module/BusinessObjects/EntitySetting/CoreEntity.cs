using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;
using System;
using System.ComponentModel;

namespace G_Office.Core
{
    // Kendi başına tablo olmaz, sadece diğer sınıflara bu yetenekleri miras verir
    [NonPersistent]
    public abstract class CoreEntity : BaseObject
    {
        protected CoreEntity(Session session) : base(session) { }

        // =========================
        // BENZERSİZ NUMARALANDIRMA (REF CODE)
        // =========================

        // Her tablo (sınıf) kendi Prefix'ini ezerek (override) belirleyebilir. Örn: Klasör için "FLD", Dosya için "DOC"
        protected virtual string GetPrefix() => "";

        private string _refCode;
        [Size(50)]
        [ModelDefault("AllowEdit", "False")] // Kullanıcı elle değiştiremesin
        [VisibleInListView(false)]           // Ana Tablolarda (Grid) GİZLE
        [VisibleInLookupListView(false)]     // Açılır menülerde (Dropdown) GİZLE
        [VisibleInDetailView(false)]         // Detay Ekranında da GİZLE
        public string RefCode
        {
            get => _refCode;
            set => SetPropertyValue(nameof(RefCode), ref _refCode, value);
        }

        // =========================
        // DURUM & YUMUŞAK SİLME (SOFT DELETE)
        // =========================
        private bool _isActive;
        [DefaultValue(true)]
        [CaptionsForBoolValues("Aktif", "Pasif")]
        public bool IsActive
        {
            get => _isActive;
            set => SetPropertyValue(nameof(IsActive), ref _isActive, value);
        }

        private bool _isDeleted;
        [Browsable(false)] // Arayüzde gizli tutuyoruz, arka planda çalışacak
        public bool IsDeleted
        {
            get => _isDeleted;
            set => SetPropertyValue(nameof(IsDeleted), ref _isDeleted, value);
        }

        // =========================
        // AUDIT (KAYIT TAKİBİ)
        // =========================
        private DateTime _createdOn;
        [ModelDefault("AllowEdit", "False")]
        [Browsable(false)]
        public DateTime CreatedOn
        {
            get => _createdOn;
            set => SetPropertyValue(nameof(CreatedOn), ref _createdOn, value);
        }

        private ApplicationUser _createdBy;
        [ModelDefault("AllowEdit", "False")]
        [Browsable(false)]
        public ApplicationUser CreatedBy
        {
            get => _createdBy;
            set => SetPropertyValue(nameof(CreatedBy), ref _createdBy, value);
        }

        private DateTime? _modifiedOn;
        [ModelDefault("AllowEdit", "False")]
        [Browsable(false)]
        public DateTime? ModifiedOn
        {
            get => _modifiedOn;
            set => SetPropertyValue(nameof(ModifiedOn), ref _modifiedOn, value);
        }

        private ApplicationUser _modifiedBy;
        [ModelDefault("AllowEdit", "False")]
        [Browsable(false)]
        public ApplicationUser ModifiedBy
        {
            get => _modifiedBy;
            set => SetPropertyValue(nameof(ModifiedBy), ref _modifiedBy, value);
        }

        // =========================
        // LIFECYCLE (YAŞAM DÖNGÜSÜ)
        // =========================
        public override void AfterConstruction()
        {
            base.AfterConstruction();

            // Varsayılan değerleri ata
            CreatedOn = DateTime.Now;
            IsActive = true;
            IsDeleted = false;

            // Yeni açılan karta varsayılan referans kodu gösterimi
            RefCode = $"{GetPrefix()}-NEW";

            if (SecuritySystem.CurrentUser is ApplicationUser user)
            {
                CreatedBy = Session.GetObjectByKey<ApplicationUser>(user.Oid);
            }
        }

        protected override void OnSaving()
        {
            base.OnSaving();

            // =========================================================================
            // 1. KISIM: AUDITING (KAYIT İZLEME)
            // =========================================================================
            if (!Session.IsNewObject(this))
            {
                ModifiedOn = DateTime.Now;

                if (SecuritySystem.CurrentUser is ApplicationUser user)
                {
                    ModifiedBy = Session.GetObjectByKey<ApplicationUser>(user.Oid);
                }
            }

            // =========================================================================
            // 2. KISIM: DİNAMİK NUMARATÖR VE FIXED-HASH MOTORU
            // =========================================================================

            // Yeni kayıt ise -> Sıfırdan Numara ve Hash üret
            if (Session.IsNewObject(this))
            {
                DynamicSequenceEngine.GenerateRefCode(Session, this);
            }
            // Mevcut kayıt ise -> Sadece DocumentSequence'daki dinamik alanlar (Şehir, Statü vb.) değiştiyse çalıştır
            else if (IsDynamicSequenceFieldUpdated())
            {
                DynamicSequenceEngine.GenerateRefCode(Session, this);
            }
        }

        /// <summary>
        /// EntitySetting -> DocumentSequence tablosunda tanımlı olan DynamicPrefixField veya DynamicSuffixField 
        /// alanlarının XPO üzerinde değişip değişmediğini (GetModified) kontrol eder.
        /// </summary>
        private bool IsDynamicSequenceFieldUpdated()
        {
            var setting = Session.FindObject<EntitySetting>(
                DevExpress.Data.Filtering.CriteriaOperator.Parse("TargetType = ? and EnableAutoNumbering = true", GetType()));

            if (setting == null || setting.DocumentSequence == null) return false;

            var seq = setting.DocumentSequence;

            // 1. Dinamik Prefix Alanı Değişti mi? (Örn: City "IST" -> "ANK")
            if (!string.IsNullOrEmpty(seq.DynamicPrefixField))
            {
                var prefixMember = ClassInfo.FindMember(seq.DynamicPrefixField);
                if (prefixMember != null && prefixMember.GetModified(this)) return true;
            }

            // 2. Dinamik Suffix Alanı Değişti mi? (Örn: Status "DRAFT" -> "ISSUED")
            if (!string.IsNullOrEmpty(seq.DynamicSuffixField))
            {
                var suffixMember = ClassInfo.FindMember(seq.DynamicSuffixField);
                if (suffixMember != null && suffixMember.GetModified(this)) return true;
            }

            return false; // Başka bir alan değiştiyse motor boşuna çalışmasın.
        }
    }
}