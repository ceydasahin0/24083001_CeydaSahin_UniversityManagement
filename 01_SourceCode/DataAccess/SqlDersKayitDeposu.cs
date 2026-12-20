using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Transactions;

namespace UniversityManagement.DataAccess
{
    public sealed class SqlDersKayitDeposu : IDersKayitDeposu
    {
        public void Ekle(int ogrenciId, int acimId, int yil, string donem)
        {
            if (ogrenciId <= 0 || acimId <= 0)
                throw new ArgumentException("Öğrenci ve açılmış ders seçin.");
            if (yil < 1900 || yil > 9998 || (donem != "Güz" && donem != "Bahar" && donem != "Yaz"))
                throw new ArgumentException("Geçerli bir dönem seçin.");

            // Son koltuğu iki kullanıcı aynı anda isteyebilir. UPDLOCK ile önce
            // ders açımını kilitleriz. Sırası gelen kullanıcı güncel sayıyı okur.
            // Ekran açıldıktan sonra dönem değiştiyse eski seçimle kayıt yapmayız.
            const string sql = @"
                DECLARE @sinir int;
                SELECT @sinir = Kontenjan FROM dbo.DersAcimi WITH (UPDLOCK,HOLDLOCK)
                WHERE AcimId=@acim AND BaslangicYili=@yil AND Donem=@donem;
                IF @sinir IS NULL
                    THROW 50201, N'Ders veya dönem değişti. Listeyi yenileyin.', 1;

                -- Önce tekrarı kontrol et. Ders dolu olsa bile doğru nedeni bildir.
                IF EXISTS (SELECT 1 FROM dbo.DersKaydi WHERE AcimId=@acim AND OgrenciId=@ogrenci)
                    THROW 50202, N'Öğrenci bu derse bu dönemde zaten kayıtlı.', 1;

                IF (SELECT COUNT(*) FROM dbo.DersKaydi WHERE AcimId=@acim) >= @sinir
                    THROW 50203, N'Ders kontenjanı dolu.', 1;

                INSERT dbo.DersKaydi(OgrenciId, AcimId) VALUES(@ogrenci, @acim);";

            Yaz(sql, p =>
            {
                p.Add("@ogrenci", SqlDbType.Int).Value = ogrenciId;
                p.Add("@acim", SqlDbType.Int).Value = acimId;
                p.Add("@yil", SqlDbType.SmallInt).Value = yil;
                p.Add("@donem", SqlDbType.NVarChar, 5).Value = donem;
            });
        }

        public void Iptal(int kayitId)
        {
            if (kayitId <= 0) throw new ArgumentException("İptal edilecek kaydı seçin.");
            // Öğrenciyi veya dersi silmeyiz. Yalnızca seçilen bağlantı satırı silinir.
            // Notun 0 olması da girilmiş not sayılır. Puan değerine değil satırın varlığına bakılır.
            const string sql = @"
                IF EXISTS (SELECT 1 FROM dbo.SinavNotu WHERE KayitId=@id)
                    THROW 50204, N'Not girilmiş ders kaydı iptal edilemez. Notlar korundu.', 1;
                DELETE FROM dbo.DersKaydi WHERE KayitId=@id;
                IF @@ROWCOUNT=0 THROW 50205, N'Kayıt artık bulunmuyor. Listeyi yenileyin.', 1;";
            Yaz(sql, p => p.Add("@id", SqlDbType.Int).Value = kayitId);
        }

        private static void Yaz(string sql, Action<SqlParameterCollection> parametreleriEkle)
        {
            var ayar = ConfigurationManager.ConnectionStrings["Universite"];
            if (ayar == null) throw new ConfigurationErrorsException("Universite bağlantısı bulunamadı.");
            try
            {
                // Kontrol ve yazma aynı işlemde yürütülür. Hata olursa Complete
                // çağrılmaz ve using bloğundan çıkarken işlem geri alınır.
                using (var islem = new TransactionScope())
                {
                    using (var baglanti = new SqlConnection(ayar.ConnectionString))
                    using (var komut = new SqlCommand(sql, baglanti))
                    {
                        parametreleriEkle(komut.Parameters);
                        baglanti.Open();
                        komut.ExecuteNonQuery();
                    }
                    islem.Complete();
                }
            }
            catch (SqlException hata)
            {
                // Mevcut UNIQUE, FK ve kontenjan tetikleyicisi de son güvenceyi sağlar.
                if (hata.Number >= 50201 && hata.Number <= 50205)
                    throw new InvalidOperationException(hata.Errors[0].Message, hata);
                if (hata.Number == 2601 || hata.Number == 2627)
                    throw new InvalidOperationException("Bu öğrenci aynı dönemde zaten kayıtlı.", hata);
                if (hata.Number == 50002)
                    throw new InvalidOperationException("Ders kontenjanı dolu.", hata);
                if (hata.Number == 547)
                    throw new InvalidOperationException("Bağlı bilgiler değişti. Listeyi yenileyin.", hata);
                throw new InvalidOperationException("Kayıt işlemi tamamlanamadı. Bağlantıyı kontrol edip listeyi yenileyin.", hata);
            }
        }
    }
}
