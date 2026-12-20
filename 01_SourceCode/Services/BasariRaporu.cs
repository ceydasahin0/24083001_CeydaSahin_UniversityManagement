using System.Data;
using System.Linq;

namespace UniversityManagement.Services
{
    public static class BasariRaporu
    {
        // Aynı dersin farklı yıllardaki grupları ayrı değerlendirilir.
        public static DataTable Hazirla(DataTable kayitlar)
        {
            var tablo = new DataTable();
            tablo.Columns.Add("Kod");
            tablo.Columns.Add("Ders");
            tablo.Columns.Add("Dönem");
            tablo.Columns.Add("Kayıt", typeof(int));
            tablo.Columns.Add("Notlu", typeof(int));
            tablo.Columns.Add("Ortalama", typeof(decimal));
            tablo.Columns.Add("En yüksek", typeof(decimal));

            // GroupBy her açılışı bir kez üretir. Nullable değerler sayesinde
            // notu girilmemiş öğrenci sayılır ancak ortalamaya sıfır olarak katılmaz.
            var gruplar = kayitlar.Rows.Cast<DataRow>()
                .GroupBy(r => (int)r["AcimId"])
                .Select(g => new {
                    Ders = g.First(),
                    Sayisi = g.Count(),
                    Puanlar = g.Where(r => !r.IsNull("Puan")).Select(r => (decimal?)r["Puan"]).ToArray()
                })
                .OrderByDescending(g => g.Puanlar.Average())
                .ThenBy(g => g.Ders["Kod"].ToString());
            foreach (var g in gruplar)
                tablo.Rows.Add(g.Ders["Kod"], g.Ders["Ders"], g.Ders["Dönem"],
                    g.Sayisi, g.Puanlar.Length, g.Puanlar.Average(), g.Puanlar.Max());
            return tablo;
        }
    }
}
