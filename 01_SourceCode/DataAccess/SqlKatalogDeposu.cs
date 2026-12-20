using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Transactions;
using UniversityManagement.Models;

namespace UniversityManagement.DataAccess
{
    public sealed class SqlKatalogDeposu : IKatalogDeposu
    {
        public void BolumKaydet(Bolum bolum, int? id)
        {
            Yaz(id.HasValue
                ? "UPDATE dbo.Bolum SET Kod=@kod, Ad=@ad WHERE BolumId=@id;"
                : "INSERT dbo.Bolum(Kod,Ad) VALUES(@kod,@ad);", p =>
            {
                p.Add("@kod", SqlDbType.NVarChar, 15).Value = bolum.Kod;
                p.Add("@ad", SqlDbType.NVarChar, 120).Value = bolum.Ad;
                if (id.HasValue) Kimlik(p, id.Value);
            }, "Bölüm kodu zaten kullanılıyor.", "Bölüm listesini yenileyin.");
        }

        public void BolumSil(int id)
        {
            // FK koruması sayesinde bağlı öğrencileri silmek veya bölümsüz bırakmak mümkün değildir.
            Yaz("DELETE FROM dbo.Bolum WHERE BolumId=@id;", p => Kimlik(p, id), "",
                "Bu bölüme bağlı öğrenci, akademisyen veya ders var. Bölüm silinmedi.");
        }

        public void DersKaydet(Ders ders, int? id, int? acimId)
        {
            if (!id.HasValue && acimId.HasValue) throw new ArgumentException("Ders kimliği eksik.");
            // SCOPE_IDENTITY yalnızca bu bağlantıda ve kapsamda eklediğimiz dersin anahtarını verir.
            string sql = id.HasValue ? @"
                UPDATE dbo.Ders SET Kod=@kod, Ad=@ad, Akts=@akts, BolumId=@bolum WHERE DersId=@id;
                IF @@ROWCOUNT=0 THROW 50101, N'Ders değişti. Listeyi yenileyin.', 1;"
                : @"INSERT dbo.Ders(Kod,Ad,Akts,BolumId) VALUES(@kod,@ad,@akts,@bolum);
                    DECLARE @id int = CONVERT(int,SCOPE_IDENTITY());";

            // Kayıtlı öğrencileri farkında olmadan başka bir döneme taşımayalım.
            sql += acimId.HasValue ? @"
                IF EXISTS (SELECT 1 FROM dbo.DersAcimi a JOIN dbo.DersKaydi k ON k.AcimId=a.AcimId
                           WHERE a.AcimId=@acim AND (a.BaslangicYili<>@yil OR a.Donem<>@donem))
                    THROW 50102, N'Kayıtlı öğrencisi olan dersin dönemi değiştirilemez.', 1;
                IF (SELECT COUNT(*) FROM dbo.DersKaydi WHERE AcimId=@acim)>@kapasite
                    THROW 50103, N'Kontenjan mevcut kayıt sayısından küçük olamaz.', 1;
                UPDATE dbo.DersAcimi SET AkademisyenId=@hoca, BaslangicYili=@yil,
                    Donem=@donem, Kontenjan=@kapasite WHERE AcimId=@acim AND DersId=@id;
                IF @@ROWCOUNT=0 THROW 50101, N'Ders açımı değişti. Listeyi yenileyin.', 1;"
                : @"INSERT dbo.DersAcimi(DersId,AkademisyenId,BaslangicYili,Donem,Kontenjan)
                    VALUES(@id,@hoca,@yil,@donem,@kapasite);";

            Yaz(sql, p =>
            {
                if (id.HasValue) Kimlik(p, id.Value);
                if (acimId.HasValue) p.Add("@acim", SqlDbType.Int).Value = acimId.Value;
                p.Add("@kod", SqlDbType.NVarChar, 20).Value = ders.Kod;
                p.Add("@ad", SqlDbType.NVarChar, 120).Value = ders.Ad;
                p.Add("@akts", SqlDbType.TinyInt).Value = ders.Akts;
                p.Add("@bolum", SqlDbType.Int).Value = ders.BolumId;
                p.Add("@hoca", SqlDbType.Int).Value = ders.AkademisyenId;
                p.Add("@yil", SqlDbType.SmallInt).Value = ders.Yil;
                p.Add("@donem", SqlDbType.NVarChar, 5).Value = ders.Donem;
                p.Add("@kapasite", SqlDbType.SmallInt).Value = ders.Kontenjan;
            }, "Ders kodu veya dersin bu dönem kaydı zaten var.", "Bölüm ve akademisyen seçimlerini kontrol edin.");
        }

        public void DersSil(int id)
        {
            // Birden çok dönem varsa toplu silmeyiz. Tek dönem bağlıysa önce onu kaldırırız.
            // DersKaydi varsa SQL yabancı anahtarı silmeyi engeller ve işlem geri alınır.
            Yaz(@"IF (SELECT COUNT(*) FROM dbo.DersAcimi WHERE DersId=@id)>1
                      THROW 50104, N'Birden çok dönemde açılan ders topluca silinemez.', 1;
                  DELETE FROM dbo.DersAcimi WHERE DersId=@id;
                  DELETE FROM dbo.Ders WHERE DersId=@id;", p => Kimlik(p, id), "",
                "Bu derse kayıtlı öğrenci var. Ders ve notlar korundu.");
        }

        private static void Kimlik(SqlParameterCollection p, int id)
        {
            p.Add("@id", SqlDbType.Int).Value = id;
        }

        private static void Yaz(string sql, Action<SqlParameterCollection> bagla, string tekrar, string iliski)
        {
            var ayar = ConfigurationManager.ConnectionStrings["Universite"];
            if (ayar == null) throw new ConfigurationErrorsException("Universite bağlantısı bulunamadı.");
            try
            {
                // Tek bir bağlantı üzerinde tüm adımlar birlikte tamamlanır.
                // Complete çağrılmadan çıkılırsa ilk tabloya yazılan değişiklik de geri alınır.
                using (var islem = new TransactionScope())
                {
                    using (var baglanti = new SqlConnection(ayar.ConnectionString))
                    using (var komut = new SqlCommand(sql, baglanti))
                    {
                        bagla(komut.Parameters);
                        baglanti.Open();
                        if (komut.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException("Kayıt bulunamadı. Listeyi yenileyin.");
                    }
                    islem.Complete();
                }
            }
            catch (SqlException hata)
            {
                if (hata.Number == 2601 || hata.Number == 2627) throw new InvalidOperationException(tekrar, hata);
                if (hata.Number == 547) throw new InvalidOperationException(iliski, hata);
                if (hata.Number == 50003 || (hata.Number >= 50101 && hata.Number <= 50104))
                    throw new InvalidOperationException(hata.Errors[0].Message, hata);
                throw new InvalidOperationException("SQL işlemi başarısız. Bağlantıyı kontrol edip listeyi yenileyin.", hata);
            }
        }
    }
}
