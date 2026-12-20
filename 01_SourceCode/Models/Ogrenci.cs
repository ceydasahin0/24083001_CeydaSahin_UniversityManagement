using System;
using System.Text.RegularExpressions;

namespace UniversityManagement.Models
{
    // Formdaki değerler ancak bütün kurallardan geçerse bir öğrenci nesnesi oluşur.
    public sealed class Ogrenci : Kisi
    {
        public string Numara { get; }
        public string Telefon { get; }
        public DateTime KayitTarihi { get; }

        public Ogrenci(string numara, string ad, string soyad, string eposta,
                       string telefon, DateTime tarih, int bolumId)
            : base(ad, soyad, eposta, bolumId)
        {
            // Numara üzerinde matematik yapmayacağız. Baştaki sıfırlar kaybolmamalı.
            Numara = Temizle(numara, "Öğrenci numarası", 20);
            if (!Regex.IsMatch(Numara, @"\A[0-9]+\z"))
                throw new ArgumentException("Öğrenci numarası yalnızca rakam içermelidir.");

            Telefon = Temizle(telefon, "Telefon", 15);
            if (!Regex.IsMatch(Telefon, @"\A[0-9]{10,15}\z"))
                throw new ArgumentException("Telefon, boşluksuz 10–15 rakamdan oluşmalıdır.");

            // SQL date alanında saat tutulmadığı için yalnızca günleri karşılaştırıyoruz.
            if (tarih.Date > DateTime.Today)
                throw new ArgumentException("Kayıt tarihi gelecekte olamaz.");
            KayitTarihi = tarih.Date;
        }

        public override string KimlikYaz()
        {
            return Ad + " " + Soyad + " • Öğrenci no " + Numara;
        }
    }
}
