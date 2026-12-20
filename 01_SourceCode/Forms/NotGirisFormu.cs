using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using UniversityManagement.DataAccess;
using UniversityManagement.Models;

namespace UniversityManagement.Forms
{
    public sealed class NotGirisFormu : Form
    {
        private readonly INotDeposu depo;
        private readonly int kayitId;
        private readonly SinavNotu onceki;
        private readonly TextBox vize = new TextBox { AccessibleName = "Vize", TabIndex = 0 };
        private readonly TextBox final = new TextBox { AccessibleName = "Final", TabIndex = 1 };
        private readonly Button kaydet = new Button { TabIndex = 2 };
        private readonly Label puan;
        private bool kaydediliyor;

        public NotGirisFormu(INotDeposu depo, DataRow satir)
        {
            this.depo = depo;
            kayitId = (int)satir["KayitId"];
            // Boş not ile gerçek bir sıfır puanı birbirinden ayırıyoruz.
            if (!satir.IsNull("Vize"))
            {
                onceki = new SinavNotu(Convert.ToInt32(satir["Vize"]), Convert.ToInt32(satir["Final"]));
                vize.Text = onceki.Vize.ToString();
                final.Text = onceki.Final.ToString();
            }

            Text = onceki == null ? "Yeni not girişi" : "Notları düzenle";
            Font = new Font("Segoe UI", 11);
            BackColor = Color.FromArgb(15, 27, 52);
            ForeColor = Color.White;
            ClientSize = new Size(580, 402);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            // Öğrenci ve ders bilgilerini sabit tutarak yanlış kayda not girme riskini azaltıyoruz.
            Etiket($"{satir["Numara"]}   ·   {satir["Öğrenci"]}", 28, 18, 524, 36, 14);
            Etiket($"{satir["Kod"]}   ·   {satir["Ders"]}   /   {satir["Dönem"]}", 28, 56, 524, 54, 10);
            Etiket($"Vize   {SinavNotu.VizeAgirligi:P0}", 28, 119, 244, 32, 11);
            Etiket($"Final   {SinavNotu.FinalAgirligi:P0}", 308, 119, 244, 32, 11);
            vize.SetBounds(28, 156, 244, 34);
            final.SetBounds(308, 156, 244, 34);
            Controls.AddRange(new Control[] { vize, final });
            puan = Etiket("", 28, 213, 524, 74, 12);
            puan.TextAlign = ContentAlignment.MiddleCenter;
            puan.BackColor = Color.FromArgb(37, 54, 84);

            var vazgec = new Button { Text = "Vazgeç", DialogResult = DialogResult.Cancel, TabIndex = 3 };
            vazgec.SetBounds(212, 322, 136, 48);
            kaydet.SetBounds(366, 322, 186, 48);
            kaydet.Text = onceki == null ? "Kaydet" : "Güncelle";
            kaydet.BackColor = Color.FromArgb(132, 28, 58);
            kaydet.FlatStyle = vazgec.FlatStyle = FlatStyle.Flat;
            kaydet.FlatAppearance.BorderSize = 0;
            Controls.AddRange(new Control[] { vazgec, kaydet });
            AcceptButton = kaydet;
            CancelButton = vazgec;

            // İki kutu da aynı doğrulamayı tetikler. Bu aşamada SQL'e yazılmaz.
            vize.TextChanged += (s, e) => Onizle();
            final.TextChanged += (s, e) => Onizle();
            kaydet.Click += async (s, e) => await Kaydet();
            FormClosing += (s, e) => { if (kaydediliyor) e.Cancel = true; };
            Onizle();
        }

        private Label Etiket(string metin, int x, int y, int en, int boy, int punto)
        {
            var etiket = new Label { Text = metin, AutoEllipsis = true,
                Font = new Font(Font.FontFamily, punto, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            etiket.SetBounds(x, y, en, boy);
            Controls.Add(etiket);
            return etiket;
        }

        private SinavNotu Oku()
        {
            // TryParse boş metin, harf ve kesirli girişleri hata fırlatmadan reddeder.
            if (!int.TryParse(vize.Text, out int v) || !int.TryParse(final.Text, out int f))
                return null;
            if (v < 0 || v > 100 || f < 0 || f > 100) return null;
            return new SinavNotu(v, f);
        }

        private void Onizle()
        {
            var notlar = Oku();
            kaydet.Enabled = notlar != null;
            puan.Text = notlar == null ? "İki alana da 0–100 arası tam sayı girin."
                : $"Başarı puanı     {notlar.BasariPuani:N2} / 100";
        }

        private async Task Kaydet()
        {
            // Denetimlere yalnızca arayüz iş parçacığında erişiyoruz.
            var yeni = Oku();
            if (yeni == null || kaydediliyor) return;
            kaydediliyor = true;
            Enabled = false;
            try
            {
                await Task.Run(() => depo.Kaydet(kayitId, onceki, yeni));
            }
            catch (Exception hata)
            {
                MessageBox.Show(this, hata.Message, "Notlar kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally
            {
                kaydediliyor = false;
                Enabled = true;
            }
            // Yalnızca başarılı işlemde ana forma yenileme sinyali verilir.
            DialogResult = DialogResult.OK;
        }
    }
}
