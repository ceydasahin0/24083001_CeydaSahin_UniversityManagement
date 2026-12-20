using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using UniversityManagement.Models;

namespace UniversityManagement.DataAccess
{
    public sealed class SqlAkademisyenDeposu : IAkademisyenDeposu
    {
        // Sicil değişebilir, birincil anahtar değişmez. İlk okunan değerleri de
        // karşılaştırarak başka penceredeki güncellemenin kaybolmasını önlüyoruz.
        private const string Kosul = @" WHERE AkademisyenId=@id AND SicilNo=@ilkSicil
            AND Ad=@ilkAd AND Soyad=@ilkSoyad AND Eposta=@ilkPosta AND BolumId=@ilkBolum";

        public void Ekle(Akademisyen kisi)
        {
            Yaz(@"INSERT INTO dbo.Akademisyen (SicilNo,Ad,Soyad,Eposta,BolumId)
                  VALUES (@sicil,@ad,@soyad,@posta,@bolum)", null, kisi);
        }

        public void Guncelle(DataRow eski, Akademisyen kisi)
        {
            Yaz(@"UPDATE dbo.Akademisyen SET SicilNo=@sicil, Ad=@ad, Soyad=@soyad,
                 Eposta=@posta, BolumId=@bolum" + Kosul, eski, kisi);
        }

        public void Sil(DataRow eski)
        {
            // DersAcimi yabancı anahtarı geçmiş dönemleri de korur.
            Yaz("DELETE FROM dbo.Akademisyen" + Kosul, eski, null);
        }

        private static void Yaz(string sql, DataRow eski, Akademisyen kisi)
        {
            var ayar = ConfigurationManager.ConnectionStrings["Universite"];
            if (ayar == null) throw new ConfigurationErrorsException("Bağlantı ayarı eksik.");
            try
            {
                using (var baglanti = new SqlConnection(ayar.ConnectionString))
                using (var komut = new SqlCommand(sql, baglanti))
                {
                    // NVarChar Türkçe karakterleri korur. Uzunluklar SQL şemasıyla aynıdır.
                    var p = komut.Parameters;
                    if (kisi != null)
                    {
                        p.Add("@sicil", SqlDbType.NVarChar, 20).Value = kisi.SicilNo;
                        p.Add("@ad", SqlDbType.NVarChar, 60).Value = kisi.Ad;
                        p.Add("@soyad", SqlDbType.NVarChar, 60).Value = kisi.Soyad;
                        p.Add("@posta", SqlDbType.NVarChar, 150).Value = kisi.Eposta;
                        p.Add("@bolum", SqlDbType.Int).Value = kisi.BolumId;
                    }
                    if (eski != null)
                    {
                        p.Add("@id", SqlDbType.Int).Value = eski["AkademisyenId"];
                        p.Add("@ilkSicil", SqlDbType.NVarChar, 20).Value = eski["SicilNo"];
                        p.Add("@ilkAd", SqlDbType.NVarChar, 60).Value = eski["Ad"];
                        p.Add("@ilkSoyad", SqlDbType.NVarChar, 60).Value = eski["Soyad"];
                        p.Add("@ilkPosta", SqlDbType.NVarChar, 150).Value = eski["E-posta"];
                        p.Add("@ilkBolum", SqlDbType.Int).Value = eski["BolumId"];
                    }
                    baglanti.Open();
                    if (komut.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Kayıt değişmiş veya silinmiş. Listeyi yenileyin.");
                }
            }
            catch (SqlException hata)
            {
                // İki kullanıcı aynı anda kaydetse bile UNIQUE son kararı verir.
                if (hata.Number == 2601 || hata.Number == 2627)
                    throw new InvalidOperationException("Sicil numarası veya e-posta başka bir akademisyene ait.", hata);
                if (hata.Number == 547)
                    throw new InvalidOperationException(kisi == null
                        ? "Bu akademisyene bağlı dersler var. Akademisyen silinmedi."
                        : "Bölüm bilgisi geçersiz. Listeyi yenileyin.", hata);
                throw new InvalidOperationException("İşlem tamamlanamadı. Veritabanı bağlantısını kontrol edin.", hata);
            }
        }
    }
}
