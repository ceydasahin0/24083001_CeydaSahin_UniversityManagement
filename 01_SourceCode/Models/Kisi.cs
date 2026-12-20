using System;
using System.Text.RegularExpressions;

namespace UniversityManagement.Models
{
    // Ortak veriler tek yerde doğrulanır. Soyut sınıftan doğrudan nesne üretilemez.
    public abstract class Kisi
    {
        public string Ad { get; }
        public string Soyad { get; }
        public string Eposta { get; }
        public int BolumId { get; }

        // Alt sınıflar base(...) ile bu kurucuyu çağırır.
        protected Kisi(string ad, string soyad, string eposta, int bolumId)
        {
            Ad = Isim(ad, "Ad");
            Soyad = Isim(soyad, "Soyad");
            Eposta = Temizle(eposta, "E-posta", 150);
            // Boşluk, çift nokta ve eksik alan adı gibi sık yapılan hataları yakala.
            if (!Regex.IsMatch(Eposta, @"\A[\p{L}0-9_%+'-]+(?:\.[\p{L}0-9_%+'-]+)*@(?:[\p{L}0-9](?:[\p{L}0-9-]*[\p{L}0-9])?\.)+\p{L}{2,}\z"))
                throw new ArgumentException("Geçerli bir e-posta girin. Örnek öğrenci@example.org");

            if (bolumId <= 0) throw new ArgumentException("Bir bölüm seçin.");
            BolumId = bolumId;
        }

        // Form gerçek türü sorgulamadan doğru kimlik bilgisini gösterebilir.
        public abstract string KimlikYaz();

        protected static string Temizle(string metin, string alan, int sinir)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException(alan + " boş bırakılamaz.");
            if (metin.Trim().Length > sinir)
                throw new ArgumentException(alan + " en fazla " + sinir + " karakter olabilir.");
            return metin.Trim();
        }

        private static string Isim(string metin, string alan)
        {
            string sonuc = Temizle(metin, alan, 60);
            // Türkçe harfleri, birleşik adları ve kesme işaretli soyadlarını kabul et.
            if (!Regex.IsMatch(sonuc, @"\A\p{L}[\p{L}\p{M}]*(?:[ '’-]\p{L}[\p{L}\p{M}]*)*\z"))
                throw new ArgumentException(alan + " alanına geçerli bir isim girin.");
            return sonuc;
        }
    }
}
