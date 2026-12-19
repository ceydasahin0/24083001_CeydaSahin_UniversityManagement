using System;
using System.Text.RegularExpressions;

namespace UniversityManagement.Models
{
    // Formdaki değerler ancak bütün kurallardan geçerse bir öğrenci nesnesi oluşur.
    public sealed class Ogrenci
    {
        public string Numara { get; }
        public string Ad { get; }
        public string Soyad { get; }
        public string Eposta { get; }
        public string Telefon { get; }
        public DateTime KayitTarihi { get; }
        public int BolumId { get; }

        public Ogrenci(string numara, string ad, string soyad, string eposta,
                       string telefon, DateTime tarih, int bolumId)
        {
            // Numara üzerinde matematik yapmayacağız. Baştaki sıfırlar kaybolmamalı.
            Numara = Temizle(numara, "Öğrenci numarası", 20);
            if (!Regex.IsMatch(Numara, @"\A[0-9]+\z"))
                throw new ArgumentException("Öğrenci numarası yalnızca rakam içermelidir.");

            Ad = Isim(ad, "Ad");
            Soyad = Isim(soyad, "Soyad");
            Eposta = Temizle(eposta, "E-posta", 150);
            // Boşluk, çift nokta ve eksik alan adı gibi sık yapılan hataları yakala.
            if (!Regex.IsMatch(Eposta, @"\A[\p{L}0-9_%+'-]+(?:\.[\p{L}0-9_%+'-]+)*@(?:[\p{L}0-9](?:[\p{L}0-9-]*[\p{L}0-9])?\.)+\p{L}{2,}\z"))
                throw new ArgumentException("Geçerli bir e-posta girin. Örnek öğrenci@example.org");

            Telefon = Temizle(telefon, "Telefon", 15);
            if (!Regex.IsMatch(Telefon, @"\A[0-9]{10,15}\z"))
                throw new ArgumentException("Telefon, boşluksuz 10–15 rakamdan oluşmalıdır.");

            // SQL date alanında saat tutulmadığı için yalnızca günleri karşılaştırıyoruz.
            if (tarih.Date > DateTime.Today)
                throw new ArgumentException("Kayıt tarihi gelecekte olamaz.");
            KayitTarihi = tarih.Date;
            if (bolumId <= 0) throw new ArgumentException("Bir bölüm seçin.");
            BolumId = bolumId;
        }

        private static string Temizle(string metin, string alan, int sinir)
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
