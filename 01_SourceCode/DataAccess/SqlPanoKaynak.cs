using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace UniversityManagement.DataAccess
{
    public sealed class SqlPanoKaynak : IPanoKaynak
    {
        // Her sonuç kümesinin satır düzeyi farklıdır.
        // Ders başına tek satır tutarak farklı dönemlerde açılan dersi iki kez saymayız.
        // İptal edilen kayıtlar tablodan silindiği için kalan kayıtların hepsi aktiftir.
        private const string Sorgu = @"
            SELECT BolumId, Kod, Ad FROM dbo.Bolum ORDER BY Ad;
            SELECT o.Numara, o.Ad, o.Soyad, b.Ad AS [Bölüm], o.Eposta AS [E-posta], o.BolumId,
                   o.OgrenciId, o.Telefon, o.KayitTarihi
            FROM dbo.Ogrenci o JOIN dbo.Bolum b ON b.BolumId=o.BolumId
            ORDER BY o.Soyad, o.Ad;
            SELECT d.Kod, d.Ad AS Ders, d.Akts AS AKTS, b.Ad AS [Bölüm], d.BolumId
            FROM dbo.Ders d JOIN dbo.Bolum b ON b.BolumId=d.BolumId ORDER BY d.Kod;
            SELECT o.Numara, o.Ad + ' ' + o.Soyad AS [Öğrenci], d.Kod, d.Ad AS Ders,
                   CONCAT(a.BaslangicYili,' ',a.Donem) AS [Dönem], n.Vize, n.FinalNotu AS [Final], n.BasariPuani AS Puan,
                   d.BolumId, k.KayitId, k.OgrenciId, k.AcimId
            FROM dbo.DersKaydi k
            JOIN dbo.Ogrenci o ON o.OgrenciId=k.OgrenciId
            JOIN dbo.DersAcimi a ON a.AcimId=k.AcimId
            JOIN dbo.Ders d ON d.DersId=a.DersId
            LEFT JOIN dbo.SinavNotu n ON n.KayitId=k.KayitId
            ORDER BY o.Numara, d.Kod;

            -- Dönemleri ayrı satırlara çoğaltmadan akademisyenin derslerini de göster.
            SELECT a.SicilNo, a.Ad, a.Soyad, a.Eposta AS [E-posta],
                   b.Ad AS [Bölüm], a.BolumId,
                   (SELECT STRING_AGG(CONVERT(nvarchar(max), CONCAT(d.Kod, ' (', da.BaslangicYili, ' ', da.Donem, ')')), ', ')
                    FROM dbo.DersAcimi da JOIN dbo.Ders d ON d.DersId=da.DersId
                    WHERE da.AkademisyenId=a.AkademisyenId) AS [Dersler], a.AkademisyenId
            FROM dbo.Akademisyen a JOIN dbo.Bolum b ON b.BolumId=a.BolumId
            ORDER BY a.Soyad, a.Ad;

            -- Katalog toplamı ile dönem satırlarını ayırıyoruz. Açılmamış dersler de görünür.
            SELECT d.Kod, d.Ad AS Ders, d.Akts AS AKTS, b.Ad AS [Bölüm],
                   a.BaslangicYili AS [Yıl], a.Donem AS [Dönem],
                   h.Ad + ' ' + h.Soyad AS Akademisyen, a.Kontenjan,
                   d.DersId, d.BolumId, a.AcimId, a.AkademisyenId
            FROM dbo.Ders d JOIN dbo.Bolum b ON d.BolumId=b.BolumId
            LEFT JOIN dbo.DersAcimi a ON a.DersId=d.DersId
            LEFT JOIN dbo.Akademisyen h ON h.AkademisyenId=a.AkademisyenId
            ORDER BY d.Kod, a.BaslangicYili DESC;";

        public DataSet Oku()
        {
            var ayar = ConfigurationManager.ConnectionStrings["Universite"];
            if (ayar == null)
                throw new ConfigurationErrorsException("Universite bağlantısı bulunamadı.");

            // Kullanıcı girdisi içermeyen sabit SELECT sorgularını tek seferde gönderiyoruz.
            // LEFT JOIN sayesinde henüz notu girilmemiş kayıt da listede görünür.
            var veri = new DataSet();
            using (var baglanti = new SqlConnection(ayar.ConnectionString))
            using (var komut = new SqlCommand(Sorgu, baglanti))
            using (var adaptor = new SqlDataAdapter(komut))
            {
                baglanti.Open();
                // Eski LocalDB kurulumlarında tabloyu silmeden puan sütununu ekle.
                // SELECT yeni sütunu ancak bu ayrı komut bittikten sonra kullanabilir.
                using (var gecis = new SqlCommand(@"
                    IF COL_LENGTH(N'dbo.SinavNotu', N'BasariPuani') IS NULL
                        ALTER TABLE dbo.SinavNotu ADD BasariPuani AS
                            (CONVERT(decimal(5,2), Vize * 0.40 + FinalNotu * 0.60)) PERSISTED;", baglanti))
                    gecis.ExecuteNonQuery();
                // Fill sonuçları belleğe kopyalar. Form açıkken bağlantı açık kalmaz.
                adaptor.Fill(veri);
            }
            // Sıralama, yukarıdaki altı SELECT ile aynı olmalıdır.
            string[] adlar = { "Bolum", "Ogrenci", "Ders", "Kayit", "Akademisyen", "Acim" };
            for (int i = 0; i < adlar.Length; i++)
                veri.Tables[i].TableName = adlar[i];
            return veri;
        }
    }
}
