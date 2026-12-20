using System;
using System.Text.RegularExpressions;

namespace UniversityManagement.Models
{
    public sealed class Akademisyen : Kisi
    {
        // Sicil numarası akademisyene özgüdür. Öğrenci numarasıyla karıştırmayız.
        public string SicilNo { get; }

        public Akademisyen(string sicil, string ad, string soyad, string eposta, int bolumId)
            : base(ad, soyad, eposta, bolumId)
        {
            SicilNo = Temizle(sicil, "Sicil numarası", 20);
            // Örnek verilerde A01 kullanılıyor. Harf, rakam ve aradaki tirelere izin veriyoruz.
            if (!Regex.IsMatch(SicilNo, @"\A[\p{L}0-9]+(?:-[\p{L}0-9]+)*\z"))
                throw new ArgumentException("Sicilde harf, rakam ve arada tire kullanın. Örnek A-103");
        }

        // Aynı çağrı, öğrencide numara, akademisyende sicil gösterir.
        public override string KimlikYaz()
        {
            return Ad + " " + Soyad + " • Sicil no " + SicilNo;
        }
    }
}
