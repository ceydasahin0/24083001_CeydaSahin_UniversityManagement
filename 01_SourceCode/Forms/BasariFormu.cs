using System.Data;
using System.Drawing;
using System.Windows.Forms;
using UniversityManagement.Services;

namespace UniversityManagement.Forms
{
    public sealed class BasariFormu : Form
    {
        public BasariFormu(DataTable kayitlar)
        {
            Text = "Akademik başarı";
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(15, 27, 52);
            ForeColor = Color.White;
            ClientSize = new Size(914, 430);
            MinimumSize = new Size(820, 350);
            Padding = new Padding(24);
            var baslik = new Label { Text = "Ders ve dönem bazında başarı", Height = 60,
                Dock = DockStyle.Top, Font = new Font("Segoe UI", 17, FontStyle.Bold) };
            var bilgi = new Label { Text = "Yalnızca kaydı olan dersler listelenir. Ortalama, notu girilen öğrenciler üzerinden hesaplanır.",
                Dock = DockStyle.Bottom, Height = 52, TextAlign = ContentAlignment.MiddleLeft };

            // Rapor yalnızca okuma amaçlıdır. Hesaplama servis katmanında yapılır.
            var tablo = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White,
                EnableHeadersVisualStyles = false, ColumnHeadersHeight = 48, BorderStyle = BorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, ForeColor = BackColor,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells };
            tablo.RowTemplate.MinimumHeight = 46;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(132, 28, 58);
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(132, 28, 58);
            tablo.DefaultCellStyle.NullValue = "—";
            tablo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(249, 230, 237);
            tablo.DefaultCellStyle.SelectionForeColor = BackColor;
            tablo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            Controls.AddRange(new Control[] { tablo, baslik, bilgi });
            tablo.DataSource = BasariRaporu.Hazirla(kayitlar);
            tablo.Columns["Ders"].FillWeight = 195;
            foreach (var ad in new[] { "Ortalama", "En yüksek" })
                tablo.Columns[ad].DefaultCellStyle.Format = "N2";
        }
    }
}
