using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UniversityManagement.Services;

namespace UniversityManagement.Forms
{
    public sealed class DersKayitFormu : Form
    {
        private readonly ComboBox ogrenci = Liste(), donem = Liste(), ders = Liste();
        private readonly Label doluluk = new Label(), uyari = new Label();
        private readonly Button kaydet = new Button();
        private readonly DataSet veri;
        private readonly DersKayitServisi servis;
        private bool yaziliyor;

        // Etiketi kullanıcı görür. İşlemi metni parçalamadan kaynak satırla yaparız.
        private sealed class Secenek
        {
            public DataRow Satir { get; }
            private readonly string etiket;
            public Secenek(DataRow satir, string etiket)
            {
                Satir = satir;
                this.etiket = etiket;
            }
            public override string ToString() => etiket;
        }

        public DersKayitFormu(DataSet veri, DersKayitServisi servis)
        {
            this.veri = veri;
            this.servis = servis;
            Text = "Yeni ders kaydı";
            Font = new Font("Segoe UI", 10);
            ClientSize = new Size(580, 414);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = MinimizeBox = false;
            BackColor = Color.White;
            ForeColor = Color.FromArgb(15, 27, 52);
            var bordo = Color.FromArgb(132, 28, 58);
            Controls.Add(new Label { Text = "    Öğrenciye ders ata", Dock = DockStyle.Top, Height = 62,
                Font = new Font("Segoe UI", 16, FontStyle.Bold), BackColor = ForeColor,
                ForeColor = Color.White, TextAlign = ContentAlignment.MiddleLeft });
            Alan("Öğrenci", ogrenci, 0);
            Alan("Dönem", donem, 1);
            Alan("Ders", ders, 2);
            doluluk.SetBounds(24, 222, 530, 56);
            uyari.SetBounds(24, 282, 530, 56);
            uyari.ForeColor = bordo;
            var iptal = new Button { Text = "Vazgeç", DialogResult = DialogResult.Cancel, TabIndex = 4 };
            iptal.SetBounds(277, 348, 125, 43);
            kaydet.SetBounds(412, 348, 143, 43);
            kaydet.Text = "Kaydı oluştur";
            kaydet.TabIndex = 3;
            kaydet.FlatStyle = FlatStyle.Flat;
            kaydet.BackColor = bordo;
            kaydet.ForeColor = Color.White;
            Controls.AddRange(new Control[] { doluluk, uyari, iptal, kaydet });
            AcceptButton = kaydet;
            CancelButton = iptal;

            // Adaş öğrenciler numaralarıyla ayırt edilir. İlk öğrenciyi otomatik seçmeyiz.
            foreach (DataRow r in veri.Tables["Ogrenci"].Rows)
                ogrenci.Items.Add(new Secenek(r, r["Numara"] + "  ·  " + r["Ad"] + " " + r["Soyad"]));

            // Katalogda olup henüz açılmamış dersler kayıt seçeneklerine dahil edilmez.
            var donemler = Acimlar().OrderByDescending(r => r["Yıl"]).Select(DonemEtiketi).Distinct();
            foreach (string ad in donemler) donem.Items.Add(ad);
            donem.SelectedIndexChanged += (s, e) => DersleriGetir();
            ogrenci.SelectedIndexChanged += (s, e) => BilgiGoster();
            ders.SelectedIndexChanged += (s, e) => BilgiGoster();
            kaydet.Click += async (s, e) => await Kaydet();
            FormClosing += (s, e) => e.Cancel = yaziliyor;
            if (donem.Items.Count == 1) donem.SelectedIndex = 0;
            BilgiGoster();
        }

        private static ComboBox Liste() => new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private void Alan(string ad, ComboBox kutu, int sira)
        {
            int y = 84 + 46 * sira;
            Controls.Add(new Label { Text = ad, Left = 24, Top = y + 3, AutoSize = true });
            kutu.SetBounds(115, y, 440, 30);
            kutu.AccessibleName = ad;
            kutu.TabIndex = sira;
            Controls.Add(kutu);
        }

        private System.Collections.Generic.IEnumerable<DataRow> Acimlar()
        {
            return veri.Tables["Acim"].Rows.Cast<DataRow>().Where(r => !r.IsNull("AcimId"));
        }

        private static string DonemEtiketi(DataRow r) => r["Yıl"] + " " + r["Dönem"];

        private void DersleriGetir()
        {
            // Dönem değişince önceki seçimi taşırsak yanlış açılışa kayıt yapılabilir.
            ders.Items.Clear();
            foreach (var r in Acimlar().Where(x => DonemEtiketi(x) == donem.Text))
                ders.Items.Add(new Secenek(r, r["Kod"] + "  ·  " + r["Ders"]));
            BilgiGoster();
        }

        private void BilgiGoster()
        {
            var acim = (ders.SelectedItem as Secenek)?.Satir;
            var kisi = (ogrenci.SelectedItem as Secenek)?.Satir;
            kaydet.Enabled = false;
            doluluk.Text = "";
            uyari.Text = "";
            if (ogrenci.Items.Count == 0) { uyari.Text = "Önce bir öğrenci ekleyin."; return; }
            if (donem.Items.Count == 0) { uyari.Text = "Kayıt için dönem bilgisi olan bir ders ekleyin."; return; }
            if (acim == null) { doluluk.Text = "Öğrenci, dönem ve ders seçin."; return; }
            int id = (int)acim["AcimId"];
            int toplam = Convert.ToInt32(acim["Kontenjan"]);
            var kayitlar = veri.Tables["Kayit"];
            int sayi = servis.Doluluk(kayitlar, id);
            doluluk.Text = acim["Akademisyen"] + "   ·   " + acim["Bölüm"] + Environment.NewLine
                + "Kayıtlı " + sayi + "   /   Kontenjan " + toplam + "   /   Boş yer " + (toplam - sayi);
            // Hızlı geri bildirim için bellekte kontrol ederiz. Son karar SQL'dedir.
            if (kisi != null && kayitlar.Rows.Cast<DataRow>().Any(r =>
                (int)r["AcimId"] == id && (int)r["OgrenciId"] == (int)kisi["OgrenciId"]))
                uyari.Text = "Öğrenci bu derse bu dönemde zaten kayıtlı.";
            else if (sayi >= toplam) uyari.Text = "Ders kontenjanı dolu.";
            else if (kisi == null) uyari.Text = "Öğrenci seçin.";
            else kaydet.Enabled = true;
        }

        private async Task Kaydet()
        {
            if (yaziliyor || !kaydet.Enabled) return;
            var kisi = ((Secenek)ogrenci.SelectedItem).Satir;
            var acim = ((Secenek)ders.SelectedItem).Satir;
            try
            {
                yaziliyor = true;
                Enabled = false;
                await Task.Run(() => servis.Ata(kisi, acim));
            }
            catch (Exception hata)
            {
                uyari.Text = hata.Message;
                return;
            }
            finally { yaziliyor = false; Enabled = true; }
            DialogResult = DialogResult.OK;
        }
    }
}
