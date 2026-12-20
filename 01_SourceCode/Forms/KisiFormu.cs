using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using UniversityManagement.DataAccess;
using UniversityManagement.Models;

namespace UniversityManagement.Forms
{
    public abstract class KisiFormu<T> : Form where T : Kisi
    {
        private readonly TextBox numara = new TextBox();
        private readonly TextBox ad = new TextBox();
        private readonly TextBox soyad = new TextBox();
        private readonly TextBox eposta = new TextBox();
        private readonly TextBox telefon = new TextBox();
        private readonly DateTimePicker tarih = new DateTimePicker { Format = DateTimePickerFormat.Short };
        private readonly ComboBox bolum = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Label uyari = new Label();
        // Tür denetimi derleme sırasında yapılır. Akademisyen, öğrenci deposuna gidemez.
        private readonly Action<T> ekle;
        private readonly Action<DataRow, T> guncelle;
        public Kisi Kaydedilen { get; private set; }
        protected abstract T Olustur(string no, string ad, string soyad, string posta,
            int bolum, string telefon, DateTime tarih);
        private readonly DataRow eski;
        private bool bekliyor;

        protected KisiFormu(Action<T> ekle, Action<DataRow, T> guncelle,
            DataTable bolumler, DataRow eski, bool ogrenci)
        {
            this.ekle = ekle;
            this.guncelle = guncelle;
            this.eski = eski;
            // Aynı formu kullanarak ekleme ve düzenleme ekranlarının ayrışmasını önlüyoruz.
            Text = ogrenci ? (eski == null ? "Yeni öğrenci" : "Öğrenciyi düzenle")
                : (eski == null ? "Yeni akademisyen" : "Akademisyeni düzenle");
            int fark = ogrenci ? 0 : 86; // İki satır yalnızca öğrenciye ait.
            Font = new Font("Segoe UI", 11);
            ClientSize = new Size(530, 504 - fark);
            BackColor = Color.White;
            ForeColor = Color.FromArgb(15, 27, 52);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = MinimizeBox = false;
            Controls.Add(new Label { Text = "    " + Text, Dock = DockStyle.Top, Height = 62,
                BackColor = ForeColor, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 16, FontStyle.Bold) });

            Alan(ogrenci ? "Öğrenci no" : "Sicil no", numara, 0);
            Alan("Ad", ad, 1);
            Alan("Soyad", soyad, 2);
            Alan("E-posta", eposta, 3);
            if (ogrenci)
            {
                Alan("Telefon", telefon, 4);
                Alan("Kayıt tarihi", tarih, 5);
            }
            Alan("Bölüm", bolum, ogrenci ? 6 : 4);
            // Metin yerine seçilen bölümün anahtarını kaydedeceğiz.
            bolum.DisplayMember = "Ad";
            bolum.ValueMember = "BolumId";
            bolum.DataSource = bolumler.Copy();
            bolum.SelectedIndex = -1;
            if (eski != null)
            {
                numara.Text = (string)eski[ogrenci ? "Numara" : "SicilNo"];
                ad.Text = (string)eski["Ad"];
                soyad.Text = (string)eski["Soyad"];
                eposta.Text = (string)eski["E-posta"];
                if (ogrenci)
                {
                    telefon.Text = (string)eski["Telefon"];
                    tarih.Value = (DateTime)eski["KayitTarihi"];
                }
                bolum.SelectedValue = eski["BolumId"];
            }

            var bordo = Color.FromArgb(132, 28, 58);
            uyari.SetBounds(24, 382 - fark, 486, 56);
            uyari.ForeColor = bordo;
            uyari.Text = ogrenci ? "Tüm alanlar zorunlu. Telefonu boşluksuz yazın."
                : "Tüm alanlar zorunlu. Sicil ve e-posta benzersiz olmalı.";
            var vazgec = new Button { Text = "Vazgeç", DialogResult = DialogResult.Cancel, TabIndex = 8 };
            vazgec.SetBounds(235, 442 - fark, 116, 42);
            var kaydet = new Button { Text = "Kaydet", BackColor = bordo, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, TabIndex = 7 };
            kaydet.SetBounds(360, 442 - fark, 146, 42);
            Controls.AddRange(new Control[] { uyari, vazgec, kaydet });
            AcceptButton = kaydet;
            CancelButton = vazgec;
            // İşlem bitmeden ikinci kayıt isteği göndermeyi ve pencerenin kapanmasını engelle.
            FormClosing += (s, e) => e.Cancel = bekliyor;
            kaydet.Click += async (s, e) => await Kaydet();
        }

        private void Alan(string baslik, Control girdi, int sira)
        {
            int y = 83 + sira * 43;
            Controls.Add(new Label { Text = baslik, Left = 24, Top = y + 2, AutoSize = true });
            girdi.SetBounds(165, y, 341, 30);
            girdi.AccessibleName = baslik;
            girdi.TabIndex = sira;
            Controls.Add(girdi);
        }

        private async Task Kaydet()
        {
            if (bekliyor) return;
            try
            {
                // Geçersiz veri modelde durur. SQL bağlantısı henüz açılmamıştır.
                var kisi = Olustur(numara.Text, ad.Text, soyad.Text, eposta.Text,
                    Convert.ToInt32(bolum.SelectedValue), telefon.Text, tarih.Value);
                bekliyor = true;
                Enabled = false;
                uyari.Text = "Kaydediliyor…";
                await Task.Run(() => {
                    if (eski == null) ekle(kisi);
                    else guncelle(eski, kisi);
                });
                Kaydedilen = kisi;
            }
            catch (Exception hata)
            {
                // Kullanıcı düzeltme yapabilsin diye pencereyi ve girişleri koru.
                uyari.Text = hata.Message;
                return;
            }
            finally
            {
                bekliyor = false;
                Enabled = true;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
