using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.Xpo;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace G_Office.Core
{
    public static class DynamicSequenceEngine
    {
        private static readonly object _lockObject = new object();

        public static void GenerateRefCode(Session session, CoreEntity targetObject)
        {
            if (session == null || targetObject == null) return;

            Type targetType = targetObject.GetType();

            lock (_lockObject)
            {
                using (UnitOfWork uow = new UnitOfWork(session.DataLayer))
                {
                    // 1. EntitySetting Üzerinden Ayarları Getir ve Otomatik Numaratör Açık mı Bak
                    EntitySetting setting = uow.FindObject<EntitySetting>(
                        CriteriaOperator.Parse("TargetType = ? and EnableAutoNumbering = true", targetType));

                    if (setting == null || setting.DocumentSequence == null)
                    {
                        return;
                    }

                    DocumentSequence seq = setting.DocumentSequence;

                    if (string.IsNullOrEmpty(seq.TargetProperty))
                    {
                        return;
                    }

                    ITypeInfo typeInfo = XafTypesInfo.Instance.FindTypeInfo(targetType);
                    IMemberInfo targetMember = typeInfo?.FindMember(seq.TargetProperty);

                    if (targetMember == null) return;

                    // Dinamik Prefix ve Suffix Değerlerini Hesapla
                    string currentPrefix = CalculatePrefix(seq, typeInfo, targetObject);
                    string currentSuffix = CalculateSuffix(seq, typeInfo, targetObject);

                    var currentValue = targetMember.GetValue(targetObject)?.ToString();

                    // =========================================================================
                    // 1. GÜVENLİK DUVARI & DİNAMİK ALAN GÜNCELLEME (KOLON ZATEN DOLUYSA)
                    // =========================================================================
                    if (!string.IsNullOrEmpty(currentValue))
                    {
                        // Base No + Year + Hash Kısmına DOKUNMADAN Prefix ve Suffix'i Yeniden Giydir
                        string updatedCode = SmartRebuildRecordNo(currentValue, currentPrefix, currentSuffix);

                        if (updatedCode != currentValue)
                        {
                            targetMember.SetValue(targetObject, updatedCode);
                        }

                        return; // Yeni numara üretme/sayacı artırma bloğuna GİRME, çık!
                    }

                    // =========================================================================
                    // 2. İLK DEFA NUMARA OLUŞTURMA SÜRECİ (KOLON BOŞSA)
                    // =========================================================================

                    string yearStr = seq.IncludeYear ? DateTime.Now.Year.ToString() : "";
                    int currentNum = seq.CurrentNumber;
                    string formattedNumber = currentNum.ToString("D5"); // 00001, 00002...

                    // GÜVENLİ VE DETERMINİSTİK (FIXED) HASH ÜRETİMİ
                    string hashStr = "";
                    if (seq.SecurityHashLength != SecurityHashLength.None)
                    {
                        int length = (int)seq.SecurityHashLength;
                        string rawInput = $"{targetObject.Oid}_{targetType.Name}_{formattedNumber}";
                        hashStr = GenerateDeterministicHash(rawInput, length);
                    }

                    // Akıllı Birleştirme
                    StringBuilder fullCode = new StringBuilder();

                    if (!string.IsNullOrEmpty(currentPrefix)) fullCode.Append(currentPrefix).Append("-");
                    if (!string.IsNullOrEmpty(yearStr)) fullCode.Append(yearStr).Append("-");

                    fullCode.Append(formattedNumber);

                    if (!string.IsNullOrEmpty(hashStr)) fullCode.Append("-").Append(hashStr);

                    if (!string.IsNullOrEmpty(currentSuffix))
                    {
                        fullCode.Append("-").Append(currentSuffix);
                    }

                    string generatedCode = fullCode.ToString();

                    // Hedef Kolona Yaz ve Sayacı Artır
                    targetMember.SetValue(targetObject, generatedCode);
                    seq.CurrentNumber += 1;
                    uow.CommitChanges();
                }
            }
        }

        /// <summary>
        /// Dinamik Prefix değerini hesaplar.
        /// </summary>
        private static string CalculatePrefix(DocumentSequence seq, ITypeInfo typeInfo, CoreEntity targetObject)
        {
            string prefix = seq.PrefixTemplate ?? "";
            if (!string.IsNullOrEmpty(seq.DynamicPrefixField))
            {
                var prefixMember = typeInfo?.FindMember(seq.DynamicPrefixField);
                var dynPrefixVal = prefixMember?.GetValue(targetObject)?.ToString();

                if (!string.IsNullOrEmpty(dynPrefixVal))
                {
                    prefix = string.IsNullOrEmpty(prefix) ? dynPrefixVal : $"{prefix}-{dynPrefixVal}";
                }
            }
            return prefix;
        }

        /// <summary>
        /// Dinamik Suffix değerini hesaplar.
        /// </summary>
        private static string CalculateSuffix(DocumentSequence seq, ITypeInfo typeInfo, CoreEntity targetObject)
        {
            string suffix = seq.SuffixTemplate ?? "";
            if (!string.IsNullOrEmpty(seq.DynamicSuffixField))
            {
                var suffixMember = typeInfo?.FindMember(seq.DynamicSuffixField);
                var dynSuffixVal = suffixMember?.GetValue(targetObject)?.ToString();

                if (!string.IsNullOrEmpty(dynSuffixVal))
                {
                    suffix = string.IsNullOrEmpty(suffix) ? dynSuffixVal : $"{suffix}-{dynSuffixVal}";
                }
            }

            if (!string.IsNullOrEmpty(suffix) && seq.WrapSuffixInParentheses)
            {
                suffix = $"({suffix})";
            }

            return suffix;
        }

        /// <summary>
        /// Mevcut RecordNo içerisindeki değişmeyen çekirdeği (Yıl + Sıra No + Hash) korur; 
        /// Değişen Prefix ve Suffix alanlarını sıfırdan giydirir.
        /// </summary>
        private static string SmartRebuildRecordNo(string currentValue, string newPrefix, string newSuffix)
        {
            if (string.IsNullOrEmpty(currentValue)) return currentValue;

            string core = ExtractCoreSequence(currentValue);

            StringBuilder rebuilt = new StringBuilder();

            if (!string.IsNullOrEmpty(newPrefix))
            {
                rebuilt.Append(newPrefix).Append("-");
            }

            rebuilt.Append(core);

            if (!string.IsNullOrEmpty(newSuffix))
            {
                rebuilt.Append("-").Append(newSuffix);
            }

            return rebuilt.ToString();
        }

        /// <summary>
        /// Metin içinden Prefix ve Suffix çöplerini ayıklayıp SADECE Numaratör Çekirdeğini bulur.
        /// </summary>
        private static string ExtractCoreSequence(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return raw;

            var match = Regex.Match(raw, @"(?:\d{4}-)?\d{3,10}(?:-[A-Za-z0-9]{2,10})?");

            if (match.Success)
            {
                return match.Value;
            }

            return Regex.Replace(raw, @"-\((.*?)\)$", "").Trim();
        }

        private static string GenerateDeterministicHash(string input, int length)
        {
            if (string.IsNullOrEmpty(input)) input = Guid.NewGuid().ToString();

            using (var sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

                StringBuilder result = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    result.Append(b.ToString("X2"));
                }

                string hexString = result.ToString();
                return hexString.Substring(0, Math.Min(length, hexString.Length));
            }
        }
    }
}