using System;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;

// Kurulum yardımcı programı. Ana uygulama çalışırken tekrar çağrılmaz.
class VeritabaniKur
{
    static int Main(string[] args)
    {
        int durum = 0;
        try
        {
            // Dosyanın konumu bilgisayarın kullanıcı adından bağımsızdır.
            string yol = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database_Setup.sql");
            string sql = File.ReadAllText(yol);
            // GO, SQL Server komutu değildir. Her bölümü aynı bağlantıda sırayla çalıştırırız.
            string[] bolumler = Regex.Split(sql, @"(?im)^[ \t]*GO[ \t]*\r?$");
            using (var baglanti = new SqlConnection(
                @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;Connect Timeout=45;Pooling=False"))
            {
                Console.WriteLine("LocalDB bağlantısı açılıyor...");
                baglanti.Open();
                Console.WriteLine("SQL Server sürümü: " + baglanti.ServerVersion);
                foreach (string bolum in bolumler)
                {
                    if (string.IsNullOrWhiteSpace(bolum)) continue;
                    using (var komut = new SqlCommand(bolum, baglanti))
                    {
                        komut.CommandTimeout = 90;
                        using (var okuyucu = komut.ExecuteReader())
                        {
                            // Son sorgu gerçek veritabanındaki kayıt sayılarını döndürür.
                            while (okuyucu.Read())
                                for (int i = 0; i < okuyucu.FieldCount; i++)
                                    Console.WriteLine("{0}: {1}", okuyucu.GetName(i), okuyucu[i]);
                        }
                    }
                }
                // Eksik bir kurulumda yalnızca satır sayılarına bakarak başarı bildirmeyelim.
                const string kontrol = @"
                    SELECT COUNT(*) FROM sys.tables
                    WHERE schema_id = SCHEMA_ID('dbo')
                    AND name IN ('Bolum','Ogrenci','Akademisyen','Ders',
                                 'DersAcimi','DersKaydi','SinavNotu')";
                using (var sorgu = new SqlCommand(kontrol, baglanti))
                {
                    if ((int)sorgu.ExecuteScalar() != 7)
                        throw new InvalidOperationException("Beklenen yedi tablo bulunamadı.");
                }
                Console.WriteLine("7 tablo doğrulandı. Kurulum tamamlandı.");
            }
        }
        catch (Exception hata)
        {
            durum = 1;
            Console.WriteLine("Kurulum tamamlanamadı. LocalDB kurulumunu ve SQL dosyasını kontrol edin.");
            Console.WriteLine(hata.GetBaseException().Message);
        }
        if (args.Length == 0)
        {
            Console.WriteLine("Kapatmak için Enter tuşuna basın.");
            Console.ReadLine();
        }
        return durum;
    }
}

