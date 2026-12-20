using System;

namespace UniversityManagement.Models
{
    // Form tek nesne üretir. Depo sabit bilgileri Ders, dönem bilgilerini DersAcimi tablosuna yazar.
    public sealed class Ders
    {
        public string Kod { get; }
        public string Ad { get; }
        public int Akts { get; }
        public int BolumId { get; }
        public int AkademisyenId { get; }
        public int Yil { get; }
        public string Donem { get; }
        public int Kontenjan { get; }

        public Ders(string kod, string ad, int akts, int bolumId, int akademisyenId,
                    int yil, string donem, int kontenjan)
        {
            Kod = KatalogKurali.Kod(kod, 20);
            Ad = KatalogKurali.Ad(ad);
            if (akts < 1 || akts > 60) throw new ArgumentException("AKTS 1–60 arasında olmalı.");
            if (bolumId <= 0) throw new ArgumentException("Bölüm seçin.");
            if (akademisyenId <= 0) throw new ArgumentException("Sorumlu akademisyen seçin.");
            if (yil < 1900 || yil > 9998) throw new ArgumentException("Başlangıç yılı 1900–9998 arasında olmalı.");
            if (donem != "Güz" && donem != "Bahar" && donem != "Yaz")
                throw new ArgumentException("Güz, Bahar veya Yaz dönemini seçin.");
            if (kontenjan < 1 || kontenjan > 32767)
                throw new ArgumentException("Kontenjan 1–32767 arasında olmalı.");
            Akts = akts;
            BolumId = bolumId;
            AkademisyenId = akademisyenId;
            Yil = yil;
            Donem = donem;
            Kontenjan = kontenjan;
        }
    }
}
