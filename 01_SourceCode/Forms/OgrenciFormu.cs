using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using UniversityManagement.DataAccess;
using UniversityManagement.Models;

namespace UniversityManagement.Forms
{
    public sealed class OgrenciFormu : Form
    {
        private readonly TextBox numara = new TextBox();
        private readonly TextBox ad = new TextBox();
        private readonly TextBox soyad = new TextBox();
        private readonly TextBox eposta = new TextBox();
        private readonly TextBox telefon = new TextBox();
        private readonly DateTimePicker tarih = new DateTimePicker { Format = DateTimePickerFormat.Short };
        private readonly ComboBox bolum = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Label uyari = new Label();
        private readonly IOgrenciDeposu depo;
        private readonly DataRow eski;
        private bool bekliyor;

        public OgrenciFormu(IOgrenciDeposu depo, DataTable bolumler, DataRow eski)
        {
            this.depo = depo;
            this.eski = eski;
            // Aynı formu kullanarak ekleme ve düzenleme ekranlarının ayrışmasını önlüyoruz.
            Text = eski == null ? "Yeni öğrenci" : "Öğrenciyi düzenle";
            Font = new Font("Segoe UI", 11);
            ClientSize = new Size(530, 504);
            BackColor = Color.White;
            ForeColor = Color.FromArgb(15, 27, 52);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = MinimizeBox = false;
            Controls.Add(new Label { Text = "    " + Text, Dock = DockStyle.Top, Height = 62,
                BackColor = ForeColor, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 16, FontStyle.Bold) });

            Alan("Öğrenci no", numara, 0);
            Alan("Ad", ad, 1);
            Alan("Soyad", soyad, 2);
            Alan("E-posta", eposta, 3);
            Alan("Telefon", telefon, 4);
            Alan("Kayıt tarihi", tarih, 5);
            Alan("Bölüm", bolum, 6);
            // Metin yerine seçilen bölümün anahtarını kaydedeceğiz.
            bolum.DisplayMember = "Ad";
            bolum.ValueMember = "BolumId";
            bolum.DataSource = bolumler.Copy();
            bolum.SelectedIndex = -1;
            if (eski != null)
            {
                numara.Text = (string)eski["Numara"];
                ad.Text = (string)eski["Ad"];
                soyad.Text = (string)eski["Soyad"];
                eposta.Text = (string)eski["E-posta"];
                telefon.Text = (string)eski["Telefon"];
                tarih.Value = (DateTime)eski["KayitTarihi"];
                bolum.SelectedValue = eski["BolumId"];
            }

            var bordo = Color.FromArgb(132, 28, 58);
            uyari.SetBounds(24, 382, 486, 56);
            uyari.ForeColor = bordo;
            uyari.Text = "Tüm alanlar zorunlu. Telefonu boşluksuz yazın.";
            var vazgec = new Button { Text = "Vazgeç", DialogResult = DialogResult.Cancel, TabIndex = 8 };
            vazgec.SetBounds(235, 442, 116, 42);
            var kaydet = new Button { Text = "Kaydet", BackColor = bordo, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, TabIndex = 7 };
            kaydet.SetBounds(360, 442, 146, 42);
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
                var ogrenci = new Ogrenci(numara.Text, ad.Text, soyad.Text, eposta.Text,
                    telefon.Text, tarih.Value, Convert.ToInt32(bolum.SelectedValue));
                bekliyor = true;
                Enabled = false;
                uyari.Text = "Kaydediliyor…";
                await Task.Run(() => {
                    if (eski == null) depo.Ekle(ogrenci);
                    else depo.Guncelle(eski, ogrenci);
                });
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
