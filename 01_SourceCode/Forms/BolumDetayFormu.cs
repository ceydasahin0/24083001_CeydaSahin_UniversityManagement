using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace UniversityManagement.Forms
{
    public sealed class BolumDetayFormu : Form
    {
        public BolumDetayFormu(DataSet veri, DataRow bolum)
        {
            Text = bolum["Kod"] + " • " + bolum["Bölüm"];
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(800, 475);
            MinimumSize = new Size(550, 360);
            BackColor = Color.FromArgb(15, 27, 52);
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1 };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(panel);

            // Öğrencinin bağlı olduğu bölüm ile dersin sahibi olan bölümü ayrı süzüyoruz.
            int id = (int)bolum["BolumId"];
            var ogrenciler = veri.Tables["Ogrenci"].Rows.Cast<DataRow>()
                .Where(r => (int)r["BolumId"] == id).OrderBy(r => r["Soyad"])
                .Select(r => new { Numara = r["Numara"], Ad = r["Ad"], Soyad = r["Soyad"], Eposta = r["E-posta"] }).ToList();
            // Ders kataloğundan okuduğumuz için aynı ders farklı dönemlerde tekrarlanmaz.
            var dersler = veri.Tables["Ders"].Rows.Cast<DataRow>()
                .Where(r => (int)r["BolumId"] == id).OrderBy(r => r["Kod"])
                .Select(r => new { Kod = r["Kod"], Ders = r["Ders"], AKTS = r["AKTS"] }).ToList();
            Liste(panel, "Öğrenciler", ogrenciler, ogrenciler.Count);
            Liste(panel, "Dersler", dersler, dersler.Count);
        }

        private static void Liste(TableLayoutPanel panel, string ad, object veri, int adet)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            panel.Controls.Add(new Label { Dock = DockStyle.Fill, ForeColor = Color.White,
                Text = ad + "   /   " + (adet == 0 ? "Kayıt yok" : adet.ToString()), TextAlign = ContentAlignment.MiddleLeft });
            var tablo = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, RowHeadersVisible = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, DataSource = veri };
            tablo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(132, 28, 58);
            panel.Controls.Add(tablo);
        }
    }
}
