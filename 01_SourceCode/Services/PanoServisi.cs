using System;
using System.Data;
using System.Linq;
using UniversityManagement.DataAccess;
using UniversityManagement.Models;

namespace UniversityManagement.Services
{
    public sealed class PanoServisi
    {
        private readonly IPanoKaynak kaynak;

        // Bağımlılığı dışarıdan alıyoruz. Servis bağlantı dizesini bilmez.
        public PanoServisi(IPanoKaynak kaynak)
        {
            this.kaynak = kaynak;
        }

        public DataSet Hazirla()
        {
            DataSet veri = kaynak.Oku();
            DataTable kayitlar = veri.Tables["Kayit"];
            kayitlar.Columns.Add("Puan", typeof(decimal));

            // Eksik notu sıfır kabul etmek ortalamayı düşürür. Boş puanı boş bırakıyoruz.
            foreach (DataRow satir in kayitlar.Rows)
            {
                if (satir.IsNull("Vize") || satir.IsNull("Final")) continue;
                var not = new SinavNotu(Convert.ToInt32(satir["Vize"]), Convert.ToInt32(satir["Final"]));
                satir["Puan"] = not.BasariPuani;
            }

            // Öğrenci kendi bölümünde, ders kaydı ise dersi açan bölümde sayılır.
            var ogrenciler = Grupla(veri.Tables["Ogrenci"]);
            var dersler = Grupla(veri.Tables["Ders"]);
            var kayit = Grupla(kayitlar);

            // Bölümlerden başladığımız için hiç öğrencisi olmayan bölüm de görünür.
            var bolumler = veri.Tables["Bolum"].Rows.Cast<DataRow>()
                .Select(b => new { Id = (int)b["BolumId"], Kod = b["Kod"], Ad = b["Ad"] })
                .OrderByDescending(b => ogrenciler[b.Id].Count()).ThenBy(b => b.Ad);
            var ozet = veri.Tables.Add("Ozet");
            ozet.Columns.Add("Kod");
            ozet.Columns.Add("Bölüm");
            ozet.Columns.Add("Öğrenci", typeof(int));
            ozet.Columns.Add("Ders", typeof(int));
            ozet.Columns.Add("Kayıt", typeof(int));
            ozet.Columns.Add("Ortalama", typeof(decimal));
            ozet.Columns.Add("BolumId", typeof(int));
            foreach (var b in bolumler)
            {
                // Nullable Average boş bir grup için null döndürür.
                var ortalama = kayit[b.Id].Where(r => !r.IsNull("Puan"))
                    .Select(r => (decimal?)r["Puan"]).Average();
                ozet.Rows.Add(b.Kod, b.Ad, ogrenciler[b.Id].Count(), dersler[b.Id].Count(),
                    kayit[b.Id].Count(), (object)ortalama ?? DBNull.Value, b.Id);
            }
            return veri;
        }

        // ToLookup aynı bölümdeki kayıtları bir araya getirir. Olmayan anahtar boş grup verir.
        private static ILookup<int, DataRow> Grupla(DataTable tablo)
        {
            return tablo.Rows.Cast<DataRow>().ToLookup(r => (int)r["BolumId"]);
        }
    }
}
