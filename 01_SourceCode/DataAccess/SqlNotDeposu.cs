using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Transactions;
using UniversityManagement.Models;

namespace UniversityManagement.DataAccess
{
    public sealed class SqlNotDeposu : INotDeposu
    {
        // KayitId öğrenciyi, dersi ve dönemi birlikte belirler.
        // PRIMARY KEY aynı kayda ikinci bir not satırı eklenmesini önler.
        private const string Ekle = @"
            INSERT dbo.SinavNotu (KayitId, Vize, FinalNotu)
            OUTPUT inserted.BasariPuani
            VALUES (@id, @vize, @final);";

        // Form açıkken başka biri notları değiştirdiyse eski ekrandan üzerine yazmayız.
        private const string Guncelle = @"
            UPDATE dbo.SinavNotu SET Vize=@vize, FinalNotu=@final
            OUTPUT inserted.BasariPuani
            WHERE KayitId=@id AND Vize=@eskiVize AND FinalNotu=@eskiFinal;";

        public void Kaydet(int kayitId, SinavNotu onceki, SinavNotu yeni)
        {
            if (yeni == null) throw new ArgumentNullException(nameof(yeni));
            string adres = ConfigurationManager.ConnectionStrings["Universite"].ConnectionString;
            try
            {
                // Complete çağrılmadan çıkılırsa işlem geri alınır.
                using (var islem = new TransactionScope())
                using (var baglanti = new SqlConnection(adres))
                using (var komut = new SqlCommand(onceki == null ? Ekle : Guncelle, baglanti))
                {
                    // Değerleri sorgu metnine eklemek yerine SQL tipleriyle gönderiyoruz.
                    komut.Parameters.Add("@id", SqlDbType.Int).Value = kayitId;
                    komut.Parameters.Add("@vize", SqlDbType.TinyInt).Value = yeni.Vize;
                    komut.Parameters.Add("@final", SqlDbType.TinyInt).Value = yeni.Final;
                    if (onceki != null)
                    {
                        komut.Parameters.Add("@eskiVize", SqlDbType.TinyInt).Value = onceki.Vize;
                        komut.Parameters.Add("@eskiFinal", SqlDbType.TinyInt).Value = onceki.Final;
                    }

                    baglanti.Open();
                    // OUTPUT ile SQL Server'ın hesapladığı puanı ikinci sorgu olmadan alırız.
                    object puan = komut.ExecuteScalar();
                    if (puan == null)
                        throw new InvalidOperationException("Kayıt değişmiş. Listeyi yenileyip tekrar deneyin.");
                    if ((decimal)puan != yeni.BasariPuani)
                        throw new InvalidOperationException("SQL ve uygulama puanları uyuşmadı. İşlem geri alındı.");
                    islem.Complete();
                }
            }
            catch (SqlException hata) when (hata.Number == 2627 || hata.Number == 2601 || hata.Number == 547)
            {
                // Başka bir oturum not eklemiş ya da ders kaydını iptal etmiş olabilir.
                throw new InvalidOperationException("Ders kaydı veya notlar değişmiş. Listeyi yenileyin.", hata);
            }
        }
    }
}
