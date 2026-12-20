using System;
using System.Text.RegularExpressions;

namespace UniversityManagement.Models
{
    public sealed class Bolum
    {
        public string Kod { get; }
        public string Ad { get; }

        public Bolum(string kod, string ad)
        {
            Kod = KatalogKurali.Kod(kod, 15);
            Ad = KatalogKurali.Ad(ad);
        }
    }

    // Bölüm ve ders aynı biçim kurallarını paylaşır. Kod uzunlukları SQL'de farklıdır.
    internal static class KatalogKurali
    {
        public static string Kod(string deger, int uzunluk)
        {
            string kod = (deger ?? "").Trim();
            if (kod.Length > uzunluk || !Regex.IsMatch(kod, @"\A[\p{L}0-9]+(?:[- ][\p{L}0-9]+)*\z"))
                throw new ArgumentException("Kod zorunlu. En fazla " + uzunluk + " karakter, harf, rakam ve arada tire veya boşluk kullanın.");
            return kod;
        }

        public static string Ad(string deger)
        {
            string ad = (deger ?? "").Trim();
            if (ad.Length > 120 || !Regex.IsMatch(ad, @"\p{L}"))
                throw new ArgumentException("Ad en az bir harf içermeli ve 120 karakteri aşmamalıdır.");
            return ad;
        }
    }
}
