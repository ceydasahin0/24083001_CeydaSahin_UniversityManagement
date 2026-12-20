using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UniversityManagement.Models;
using UniversityManagement.DataAccess;

namespace UniversityManagement.Forms
{
    public sealed class KatalogFormu : Form
    {
        private readonly TextBox kod = new TextBox(), ad = new TextBox();
        private readonly ComboBox bolum = Secim(), hoca = Secim(), donem = Secim();
        private readonly NumericUpDown akts = Sayi(1, 60, 5);
        private readonly NumericUpDown yil = Sayi(1900, 9998, DateTime.Today.Year);
        private readonly NumericUpDown kapasite = Sayi(1, 32767, 30);
        private readonly Label uyari = new Label();
        private readonly IKatalogDeposu depo;
        private readonly bool ders;
        private readonly int? id, acimId;
        private bool yaziliyor;

        public KatalogFormu(IKatalogDeposu depo, DataSet veri, bool ders, DataRow satir)
        {
            this.depo = depo;
            this.ders = ders;
            Text = (ders ? "Ders" : "Bölüm") + (satir == null ? " ekle" : " düzenle");
            Font = new Font("Segoe UI", 10);
            ForeColor = Color.FromArgb(15, 27, 52);
            BackColor = Color.White;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            int alt = ders ? 397 : 157;
            ClientSize = new Size(550, alt + 114);
            Controls.Add(new Label { Text = "    " + Text, Dock = DockStyle.Top, Height = 55,
                TextAlign = ContentAlignment.MiddleLeft, BackColor = ForeColor, ForeColor = Color.White,
                Font = new Font("Segoe UI", 15, FontStyle.Bold) });
            Alan(ders ? "Ders kodu" : "Bölüm kodu", kod, 0);
            Alan(ders ? "Ders adı" : "Bölüm adı", ad, 1);
            if (ders)
            {
                Alan("Bölüm", bolum, 2);
                Alan("AKTS", akts, 3);
                Alan("Akademisyen", hoca, 4);
                Alan("Başlangıç yılı", yil, 5);
                Alan("Dönem", donem, 6);
                Alan("Kontenjan", kapasite, 7);
                // Adaş akademisyenler sicilden ayırt edilebilir. Veritabanına yalnızca ID gider.
                bolum.DisplayMember = "Ad";
                bolum.ValueMember = "BolumId";
                bolum.DataSource = veri.Tables["Bolum"].Copy();
                hoca.DisplayMember = "Etiket";
                hoca.ValueMember = "Id";
                hoca.DataSource = veri.Tables["Akademisyen"].Rows.Cast<DataRow>()
                    .Select(r => new { Id = (int)r["AkademisyenId"],
                        Etiket = r["Ad"] + " " + r["Soyad"] + " · " + r["SicilNo"] }).ToList();
                bolum.SelectedIndex = hoca.SelectedIndex = -1;
                donem.Items.AddRange(new object[] { "Güz", "Bahar", "Yaz" });
            }

            // Yeni kayıtta id boş kalır. Düzenlemede eski kod yerine kalıcı anahtarı kullanırız.
            if (satir != null)
            {
                kod.Text = (string)satir["Kod"];
                ad.Text = (string)satir[ders ? "Ders" : "Bölüm"];
                id = (int)satir[ders ? "DersId" : "BolumId"];
                if (ders)
                {
                    akts.Value = Convert.ToDecimal(satir["AKTS"]);
                    bolum.SelectedValue = satir["BolumId"];
                    if (!satir.IsNull("AcimId"))
                    {
                        acimId = (int)satir["AcimId"];
                        hoca.SelectedValue = satir["AkademisyenId"];
                        donem.SelectedItem = satir["Dönem"];
                        yil.Value = Convert.ToDecimal(satir["Yıl"]);
                        kapasite.Value = Convert.ToDecimal(satir["Kontenjan"]);
                    }
                }
            }
            var bordo = Color.FromArgb(132, 28, 58);
            uyari.SetBounds(22, alt, 510, 50);
            uyari.ForeColor = bordo;
            uyari.Text = ders && id.HasValue
                ? "Kod, ad, AKTS ve bölüm tüm dönemler için ortaktır."
                : "Tüm alanlar zorunlu. Kod benzersiz olmalıdır.";
            var iptal = new Button { Text = "Vazgeç", DialogResult = DialogResult.Cancel, TabIndex = 9 };
            var kaydet = new Button { Text = "Kaydet", BackColor = bordo, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, TabIndex = 8 };
            iptal.SetBounds(268, alt + 52, 122, 40);
            kaydet.SetBounds(400, alt + 52, 130, 40);
            Controls.AddRange(new Control[] { uyari, iptal, kaydet });
            AcceptButton = kaydet;
            CancelButton = iptal;
            FormClosing += (s, e) => e.Cancel = yaziliyor;
            kaydet.Click += async (s, e) => await Kaydet();
        }

        private async Task Kaydet()
        {
            if (yaziliyor) return;
            try
            {
                // Kontroller yalnızca arayüz iş parçacığında okunur. SQL arka planda çalışır.
                Action yaz;
                if (ders)
                {
                    var model = new Ders(kod.Text, ad.Text, (int)akts.Value, Convert.ToInt32(bolum.SelectedValue),
                        Convert.ToInt32(hoca.SelectedValue), (int)yil.Value, donem.Text, (int)kapasite.Value);
                    yaz = () => depo.DersKaydet(model, id, acimId);
                }
                else
                {
                    var model = new Bolum(kod.Text, ad.Text);
                    yaz = () => depo.BolumKaydet(model, id);
                }
                yaziliyor = true;
                Enabled = false;
                await Task.Run(yaz);
            }
            catch (Exception hata)
            {
                // Başarısız denemede alanları temizlemiyoruz. Kullanıcı hatayı düzeltebilir.
                uyari.Text = hata.Message;
                return;
            }
            finally { yaziliyor = false; Enabled = true; }
            DialogResult = DialogResult.OK;
        }

        private void Alan(string metin, Control kutu, int sira)
        {
            int y = 72 + sira * 40;
            Controls.Add(new Label { Left = 22, Top = y + 3, AutoSize = true, Text = metin });
            kutu.SetBounds(155, y, 375, 28);
            kutu.TabIndex = sira;
            kutu.AccessibleName = metin;
            Controls.Add(kutu);
        }

        private static ComboBox Secim() => new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private static NumericUpDown Sayi(int min, int max, int deger) =>
            new NumericUpDown { Maximum = max, Minimum = min, Value = deger };
    }
}
