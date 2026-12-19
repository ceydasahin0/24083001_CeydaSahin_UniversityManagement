using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using UniversityManagement.Models;

namespace UniversityManagement.DataAccess
{
    public sealed class SqlOgrenciDeposu : IOgrenciDeposu
    {
        // Kullanıcının gördüğü ilk değerler hâlâ geçerli mi?
        // Başka bir pencerede değişen kaydı fark etmeden ezmeyi veya silmeyi önler.
        private const string EskiKayit = @" WHERE OgrenciId=@id AND Numara=@eskiNumara
            AND Ad=@eskiAd AND Soyad=@eskiSoyad AND Eposta=@eskiEposta
            AND Telefon=@eskiTelefon AND KayitTarihi=@eskiTarih AND BolumId=@eskiBolum";

        public void Ekle(Ogrenci yeni)
        {
            // OgrenciId sütununu SQL Server otomatik üretir.
            Calistir(@"INSERT INTO dbo.Ogrenci (Numara,Ad,Soyad,Eposta,Telefon,KayitTarihi,BolumId)
                       VALUES (@numara,@ad,@soyad,@eposta,@telefon,@tarih,@bolum)", null, yeni);
        }

        public void Guncelle(DataRow onceki, Ogrenci yeni)
        {
            Calistir(@"UPDATE dbo.Ogrenci SET Numara=@numara, Ad=@ad, Soyad=@soyad,
                Eposta=@eposta, Telefon=@telefon, KayitTarihi=@tarih, BolumId=@bolum" + EskiKayit, onceki, yeni);
        }

        public void Sil(DataRow onceki)
        {
            // DersKaydi yabancı anahtarı, bağlı ders ve notların kaybolmasını engeller.
            Calistir("DELETE FROM dbo.Ogrenci" + EskiKayit, onceki, null);
        }

        private static void Calistir(string sql, DataRow eski, Ogrenci yeni)
        {
            try
            {
                var ayar = ConfigurationManager.ConnectionStrings["Universite"];
                if (ayar == null) throw new ConfigurationErrorsException("Bağlantı ayarı eksik.");
                using (var baglanti = new SqlConnection(ayar.ConnectionString))
                using (var komut = new SqlCommand(sql, baglanti))
                {
                    // Kullanıcı girdileri SQL metnine eklenmez. Türler tabloyla eşleşir.
                    var p = komut.Parameters;
                    if (yeni != null)
                    {
                        p.Add("@numara", SqlDbType.VarChar, 20).Value = yeni.Numara;
                        p.Add("@ad", SqlDbType.NVarChar, 60).Value = yeni.Ad;
                        p.Add("@soyad", SqlDbType.NVarChar, 60).Value = yeni.Soyad;
                        p.Add("@eposta", SqlDbType.NVarChar, 150).Value = yeni.Eposta;
                        p.Add("@telefon", SqlDbType.VarChar, 15).Value = yeni.Telefon;
                        p.Add("@tarih", SqlDbType.Date).Value = yeni.KayitTarihi;
                        p.Add("@bolum", SqlDbType.Int).Value = yeni.BolumId;
                    }
                    if (eski != null)
                    {
                        p.Add("@id", SqlDbType.Int).Value = eski["OgrenciId"];
                        p.Add("@eskiNumara", SqlDbType.VarChar, 20).Value = eski["Numara"];
                        p.Add("@eskiAd", SqlDbType.NVarChar, 60).Value = eski["Ad"];
                        p.Add("@eskiSoyad", SqlDbType.NVarChar, 60).Value = eski["Soyad"];
                        p.Add("@eskiEposta", SqlDbType.NVarChar, 150).Value = eski["E-posta"];
                        p.Add("@eskiTelefon", SqlDbType.VarChar, 15).Value = eski["Telefon"];
                        p.Add("@eskiTarih", SqlDbType.Date).Value = eski["KayitTarihi"];
                        p.Add("@eskiBolum", SqlDbType.Int).Value = eski["BolumId"];
                    }
                    baglanti.Open();
                    // Tek bir komut atomiktir. Sıfır satır değişmişse başarı bildirmeyelim.
                    if (komut.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("Kayıt değişmiş veya silinmiş. Listeyi yenileyin.");
                }
            }
            catch (SqlException hata)
            {
                // Benzersizliği veritabanında korumak eşzamanlı eklemelerde de güvenlidir.
                if (hata.Number == 2601 || hata.Number == 2627)
                    throw new InvalidOperationException("Bu öğrenci numarası zaten kayıtlı.", hata);
                if (hata.Number == 547)
                    throw new InvalidOperationException(yeni == null
                        ? "Öğrencinin ders kaydı var. Ders ve not bilgileri korundu, öğrenci silinmedi."
                        : "Bölüm ve kayıt bilgilerini kontrol edin.", hata);
                throw new InvalidOperationException("SQL işlemi tamamlanamadı. Bağlantıyı ve listeyi kontrol edin.", hata);
            }
        }
    }
}
