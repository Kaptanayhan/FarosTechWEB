using System;
using System.Text;

namespace G_Office.Core.Helpers;

public enum Language
{
    TR,
    EN
}

public static class NumberToWordsHelper
{
    #region Sözlükler

    // İNGİLİZCE
    private static readonly string[] EnUnits = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
    private static readonly string[] EnTens = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

    // TÜRKÇE
    private static readonly string[] TrUnits = { "", "Bir", "İki", "Üç", "Dört", "Beş", "Altı", "Yedi", "Sekiz", "Dokuz" };
    private static readonly string[] TrTens = { "", "On", "Yirmi", "Otuz", "Kırk", "Elli", "Atmış", "Yetmiş", "Meksan", "Doksan" };

    #endregion

    #region Extension Metotlar

    /// <summary>
    /// Tam sayıları yazıya çevirir (Dil Seçenekli)
    /// Örn: 1250.ToWords(Language.TR) -> "Bin İki Yüz Elli"
    /// </summary>
    public static string ToWords(this long number, Language lang = Language.EN)
    {
        if (number == 0) return lang == Language.TR ? "Sıfır" : "Zero";

        if (number < 0)
            return (lang == Language.TR ? "Eksi " : "Minus ") + Math.Abs(number).ToWords(lang);

        return lang switch
        {
            Language.TR => ConvertToTr(number).Trim(),
            Language.EN => ConvertToEn(number).Trim(),
            _ => ConvertToEn(number).Trim()
        };
    }

    /// <summary>
    /// Parasak (Decimal) değerleri kuruşu/centi ile birlikte yazıya çevirir.
    /// Örn: 1250.50m.ToCurrencyWords("USD", "Cents", Language.EN) -> "One Thousand Two Hundred Fifty USD and Fifty Cents"
    /// Örn: 1250.50m.ToCurrencyWords("TL", "Kuruş", Language.TR) -> "Bin İki Yüz Elli TL Elli Kuruş"
    /// </summary>
    public static string ToCurrencyWords(this decimal amount, string mainUnit = "USD", string subUnit = "Cents", Language lang = Language.EN)
    {
        long mainPart = (long)Math.Truncate(amount);
        long subPart = (long)Math.Round((amount - mainPart) * 100);

        string mainWords = mainPart.ToWords(lang);
        string result = $"{mainWords} {mainUnit}".Trim();

        if (subPart > 0)
        {
            string subWords = subPart.ToWords(lang);
            string separator = lang == Language.TR ? " " : " and ";
            result += $"{separator}{subWords} {subUnit}";
        }

        return result;
    }

    #endregion

    #region Algoritmalar

    private static string ConvertToEn(long number)
    {
        if (number < 20) return EnUnits[number];
        if (number < 100) return EnTens[number / 10] + (number % 10 > 0 ? " " + EnUnits[number % 10] : "");
        if (number < 1000) return EnUnits[number / 100] + " Hundred" + (number % 100 > 0 ? " " + ConvertToEn(number % 100) : "");
        if (number < 1_000_000) return ConvertToEn(number / 1000) + " Thousand" + (number % 1000 > 0 ? " " + ConvertToEn(number % 1000) : "");
        if (number < 1_000_000_000) return ConvertToEn(number / 1_000_000) + " Million" + (number % 1_000_000 > 0 ? " " + ConvertToEn(number % 1_000_000) : "");
        if (number < 1_000_000_000_000) return ConvertToEn(number / 1_000_000_000) + " Billion" + (number % 1_000_000_000 > 0 ? " " + ConvertToEn(number % 1_000_000_000) : "");

        return ConvertToEn(number / 1_000_000_000_000) + " Trillion" + (number % 1_000_000_000_000 > 0 ? " " + ConvertToEn(number % 1_000_000_000_000) : "");
    }

    private static string ConvertToTr(long number)
    {
        if (number == 0) return "";

        var sb = new StringBuilder();

        if (number >= 1_000_000_000_000)
        {
            long count = number / 1_000_000_000_000;
            sb.Append((count == 1 ? "" : ConvertToTr(count) + " ") + "Trilyon ");
            number %= 1_000_000_000_000;
        }

        if (number >= 1_000_000_000)
        {
            long count = number / 1_000_000_000;
            sb.Append((count == 1 ? "" : ConvertToTr(count) + " ") + "Milyar ");
            number %= 1_000_000_000;
        }

        if (number >= 1_000_000)
        {
            long count = number / 1_000_000;
            sb.Append((count == 1 ? "" : ConvertToTr(count) + " ") + "Milyon ");
            number %= 1_000_000;
        }

        if (number >= 1000)
        {
            long count = number / 1000;
            // Türkçe kuralı: "Bir Bin" denmez, sadece "Bin" denir.
            sb.Append((count == 1 ? "" : ConvertToTr(count) + " ") + "Bin ");
            number %= 1000;
        }

        if (number >= 100)
        {
            long count = number / 100;
            // Türkçe kuralı: "Bir Yüz" denmez, sadece "Yüz" denir.
            sb.Append((count == 1 ? "" : TrUnits[count] + " ") + "Yüz ");
            number %= 100;
        }

        if (number >= 10)
        {
            sb.Append(TrTens[number / 10] + " ");
            number %= 10;
        }

        if (number > 0)
        {
            sb.Append(TrUnits[number] + " ");
        }

        return sb.ToString();
    }

    #endregion
}