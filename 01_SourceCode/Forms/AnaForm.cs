using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UniversityManagement.Services;
using UniversityManagement.Models;
using UniversityManagement.DataAccess;

namespace UniversityManagement.Forms
{
    public sealed class AnaForm : Form
    {
        private static readonly Color Lacivert = Color.FromArgb(15, 27, 52);
        private static readonly Color Bordo = Color.FromArgb(132, 28, 58);
        private static readonly Color Soluk = Color.FromArgb(190, 204, 227);
        private readonly PanoServisi servis;
        private readonly DataGridView tablo = new DataGridView();
        private readonly TextBox arama = new TextBox();
        private readonly Label durum = new Label();
        // Serbest metin araması ile seçili ölçüt aynı anda uygulanabilir.
        private readonly ComboBox olcut = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Top, DropDownWidth = 440, IntegralHeight = true };
        private readonly Panel secici = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 14, 12, 0) };
        private Func<DataRow, bool>[] kosullar;
        private readonly Label aciklama = new Label();
        private readonly Button yenile = Dugme("Yenile");
        private readonly Button[] kartlar = new Button[5];
        private readonly string[] adlar = { "Ozet", "Ogrenci", "Ders", "Kayit", "Akademisyen" };
        private readonly string[] basliklar = { "Bölüm", "Öğrenci", "Ders", "Aktif ders kaydı", "Akademisyen" };
        private DataSet veri;
        private int secim;

        private readonly DersKayitServisi kayitServisi;
        private readonly Button duzenle = Dugme("Düzenle");
        private readonly Button silDugmesi = Dugme("Sil");
        private readonly IKatalogDeposu katalog;
        private readonly Button detay = Dugme("Detay");
        private readonly IOgrenciDeposu depo;
        private readonly IAkademisyenDeposu akademisyenDeposu;
        private readonly Button ekle = Dugme("+ Öğrenci");
        private bool AkademisyenSecili => adlar[secim] == "Akademisyen";
        private readonly FlowLayoutPanel islemler = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 355 };
        private readonly INotDeposu notDeposu;

        public AnaForm(PanoServisi servis, IOgrenciDeposu depo, IAkademisyenDeposu akademisyenDeposu, IKatalogDeposu katalog, DersKayitServisi kayitServisi,
            INotDeposu notDeposu)
        {
            this.notDeposu = notDeposu;
            this.kayitServisi = kayitServisi;
            this.katalog = katalog;
            this.servis = servis;
            this.depo = depo;
            this.akademisyenDeposu = akademisyenDeposu;
            Text = "Üniversite  /  Öğrenci ve Ders Yönetimi";
            Font = new Font("Segoe UI", 10);
            BackColor = Lacivert;
            ForeColor = Color.White;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1080, 650);
            MinimumSize = new Size(980, 550);

            // Satırların yalnızca tabloya ayrılan bölümü pencereyle birlikte büyür.
            var sayfa = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24, 14, 24, 12),
                ColumnCount = 1, RowCount = 6 };
            sayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            foreach (int h in new[] { 32, 64, 116, 62, 0, 40 })
                sayfa.RowStyles.Add(h == 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, h));
            Controls.Add(sayfa);
            sayfa.Controls.Add(Yazi("KAMPÜS    /    ÖĞRENCİ VE DERS YÖNETİMİ", 10, Soluk), 0, 0);

            var ust = new Panel { Dock = DockStyle.Fill };
            ust.Controls.Add(Yazi("Akademik genel bakış", 21, Color.White));
            var rapor = Dugme("Başarı raporu");
            rapor.Dock = DockStyle.Right;
            rapor.Click += (s, e) =>
            {
                if (veri == null || !yenile.Enabled) return;
                using (var form = new BasariFormu(veri.Tables["Kayit"])) form.ShowDialog(this);
            };
            ust.Controls.Add(rapor);
            var hesap = Dugme("Not hesapla");
            hesap.Dock = yenile.Dock = DockStyle.Right;
            yenile.BackColor = Bordo;
            ust.Controls.Add(hesap);
            ust.Controls.Add(yenile);
            sayfa.Controls.Add(ust, 0, 1);
            // Önceki not formunu bağımsız bir hesaplayıcı olarak erişilebilir tutuyoruz.
            hesap.Click += (s, e) => { using (var pencere = new NotFormu()) pencere.ShowDialog(this); };
            yenile.Click += async (s, e) => await Yukle();

            var satir = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = kartlar.Length, RowCount = 1 };
            for (int i = 0; i < kartlar.Length; i++)
            {
                // Her olay kendi sütun numarasını yakalamalıdır.
                int indis = i;
                satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / kartlar.Length));
                var kart = kartlar[i] = Dugme(basliklar[i]);
                kart.Dock = DockStyle.Fill;
                kart.Margin = new Padding(i == 0 ? 0 : 6, 12, i == kartlar.Length - 1 ? 0 : 6, 6);
                kart.TextAlign = ContentAlignment.MiddleLeft;
                kart.Padding = new Padding(14, 0, 0, 0);
                kart.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                kart.Click += (s, e) => Sec(indis);
                satir.Controls.Add(kart, i, 0);
            }
            sayfa.Controls.Add(satir, 0, 2);

            var filtre = new Panel { Dock = DockStyle.Fill };
            aciklama.Dock = DockStyle.Fill;
            aciklama.TextAlign = ContentAlignment.MiddleLeft;
            aciklama.AutoEllipsis = true;
            filtre.Controls.Add(aciklama);
            secici.Controls.Add(olcut);
            filtre.Controls.Add(secici);
            olcut.SelectionChangeCommitted += (s, e) => Listele();
            var kutu = new Panel { Width = 253, Dock = DockStyle.Right, Padding = new Padding(45, 15, 0, 0) };
            kutu.Controls.Add(new Label { Text = "Ara", Left = 4, Top = 16, AutoSize = true });
            arama.Dock = DockStyle.Top;
            arama.AccessibleName = "Listedeki kayıtlarda ara";
            kutu.Controls.Add(arama);
            var sil = silDugmesi;
            ekle.BackColor = Bordo;
            foreach (Button b in new[] { ekle, duzenle, sil, detay })
            {
                b.Size = new Size(b == ekle ? 145 : 91, 36);
                b.Margin = new Padding(2, 10, 4, 0);
                islemler.Controls.Add(b);
            }
            detay.Click += (s, e) => BolumuGoster();
            tablo.CellDoubleClick += (s, e) => {
                if (secim == 0 && e.RowIndex >= 0) BolumuGoster();
            };
            ekle.Click += async (s, e) => await Islem(true, false);
            duzenle.Click += async (s, e) => await Islem(false, false);
            sil.Click += async (s, e) => await Islem(false, true);
            filtre.Controls.Add(islemler);
            filtre.Controls.Add(kutu);
            sayfa.Controls.Add(filtre, 0, 3);
            arama.TextChanged += (s, e) => Listele();

            TabloyuBicimlendir();
            sayfa.Controls.Add(tablo, 0, 4);
            durum.Dock = DockStyle.Fill;
            durum.ForeColor = Soluk;
            durum.TextAlign = ContentAlignment.MiddleLeft;
            sayfa.Controls.Add(durum, 0, 5);
            Sec(0);
            // Form çizildikten sonra sorguyu başlatmak ilk açılışta boş pencereyi önler.
            Shown += async (s, e) => await Yukle();
        }

        private DataRow SeciliSatir()
        {
            // Sıralama ve arama sonrasında da satırın gerçek kimliğini kullanırız.
            if (tablo.SelectedRows.Count != 1) return null;
            return (tablo.SelectedRows[0].DataBoundItem as DataRowView)?.Row;
        }

        private void BolumuGoster()
        {
            if (veri == null || secim != 0 || !yenile.Enabled) return;
            var bolum = SeciliSatir();
            if (bolum == null) { MessageBox.Show(this, "Önce bir bölüm seçin."); return; }
            using (var form = new BolumDetayFormu(veri, bolum)) form.ShowDialog(this);
        }

        private async Task NotIslemi()
        {
            var satir = SeciliSatir();
            if (satir == null)
            {
                MessageBox.Show(this, "Önce bir ders kaydı seçin.", "Not girişi");
                return;
            }

            using (var form = new NotGirisFormu(notDeposu, satir))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
            }

            // Güncel puanı ve bölüm ortalamalarını veritabanından yeniden al.
            var eskiVeri = veri;
            await Yukle();
            if (IsDisposed || eskiVeri == veri || secim != 3) return;
            durum.Text = "Notlar kaydedildi.    /    " + durum.Text;
            // Yenileme sonrası aynı öğrencinin aynı dönem kaydında kal.
            foreach (DataGridViewRow sat in tablo.Rows)
            {
                var kaynak = sat.DataBoundItem as DataRowView;
                if (kaynak == null || !Equals(kaynak["KayitId"], satir["KayitId"])) continue;
                tablo.CurrentCell = sat.Cells["Vize"];
                break;
            }
        }

        private async Task DersKaydiIslemi(bool yeni)
        {
            if (yeni)
            {
                using (var form = new DersKayitFormu(veri, kayitServisi))
                    if (form.ShowDialog(this) != DialogResult.OK) return;
            }
            else
            {
                var satir = SeciliSatir();
                if (satir == null) { MessageBox.Show(this, "İptal edilecek kaydı seçin."); return; }
                if (!satir.IsNull("Vize") || !satir.IsNull("Final"))
                {
                    MessageBox.Show(this, "Not girilmiş ders kaydı iptal edilemez.", "Kayıt korunuyor");
                    return;
                }
                // İsim ve dönemle onay iste. Yanlışlıkla Enter'a basılırsa Hayır seçilir.
                string soru = satir["Numara"] + " • " + satir["Öğrenci"] + Environment.NewLine
                    + satir["Kod"] + " • " + satir["Ders"] + " • " + satir["Dönem"]
                    + Environment.NewLine + "Bu ders kaydı iptal edilsin mi?";
                if (MessageBox.Show(this, soru, "Ders kaydını iptal et", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                try
                {
                    Enabled = false;
                    await Task.Run(() => kayitServisi.Iptal(satir));
                }
                catch (Exception hata)
                {
                    Enabled = true;
                    MessageBox.Show(this, hata.Message, "Kayıt iptali", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                finally { Enabled = true; }
            }
            // Veritabanından tekrar okuyarak hem özetleri hem doluluk bilgisini güncelle.
            OlcutleriDoldur(false);
            arama.Clear();
            MessageBox.Show(this, yeni ? "Ders kaydı oluşturuldu." : "Ders kaydı iptal edildi.");
            await Yukle();
        }

        private async Task Islem(bool yeni, bool sil)
        {
            if (veri == null || !yenile.Enabled) return;
            if (secim == 3)
            {
                if (yeni || sil) await DersKaydiIslemi(yeni);
                else await NotIslemi();
                return;
            }
            if (secim == 1 || AkademisyenSecili)
            {
                await KisiIslemi(yeni, sil);
                return;
            }
            if (secim != 0 && secim != 2) return;
            bool ders = secim == 2;
            var eski = yeni ? null : SeciliSatir();
            if (!yeni && eski == null) { MessageBox.Show(this, "Önce bir satır seçin."); return; }
            if (sil)
            {
                string soru = eski["Kod"] + " • " + eski[ders ? "Ders" : "Bölüm"]
                    + (ders ? " dersi ve varsa tek dönem açımı silinsin mi?" : " bölümü silinsin mi?");
                if (MessageBox.Show(this, soru, "Silmeyi onayla", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                try
                {
                    Enabled = false;
                    int id = (int)eski[ders ? "DersId" : "BolumId"];
                    await Task.Run(() => {
                        if (ders) katalog.DersSil(id);
                        else katalog.BolumSil(id);
                    });
                }
                catch (Exception hata)
                {
                    Enabled = true;
                    MessageBox.Show(this, hata.Message, "Silme işlemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                finally { Enabled = true; }
            }
            else
            {
                using (var form = new KatalogFormu(katalog, veri, ders, eski))
                    if (form.ShowDialog(this) != DialogResult.OK) return;
            }
            OlcutleriDoldur(false);
            arama.Clear();
            MessageBox.Show(this, basliklar[secim] + (sil ? " silindi." : yeni ? " eklendi." : " güncellendi."));
            await Yukle();
        }

        private async Task KisiIslemi(bool yeni, bool sil)
        {
            if (veri == null || !yenile.Enabled) return;
            // Filtreleme ve sıralama satır konumunu değiştirir. Ekran sıra numarasını ID sanmayız.
            // Gizli sütunda odak kalırsa CurrentRow boş olabilir. Seçilen satırı kullan.
            var satir = tablo.SelectedRows.Count == 1
                ? tablo.SelectedRows[0].DataBoundItem as DataRowView : null;
            if (!yeni && satir == null)
            {
                MessageBox.Show(this, "Önce listeden bir kişi seçin.");
                return;
            }
            DataRow eski = yeni ? null : satir.Row;
            string mesaj = basliklar[secim] + " silindi.";
            if (sil)
            {
                string soru = eski[AkademisyenSecili ? "SicilNo" : "Numara"] + " • " + eski["Ad"] + " " + eski["Soyad"]
                    + " adlı kişi kalıcı olarak silinsin mi?";
                if (MessageBox.Show(this, soru, "Kaydı sil", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                try
                {
                    Enabled = false;
                    Action<DataRow> silme = depo.Sil;
                    if (AkademisyenSecili) silme = akademisyenDeposu.Sil;
                    await Task.Run(() => silme(eski));
                }
                catch (Exception hata)
                {
                    Enabled = true;
                    MessageBox.Show(this, hata.Message, "Silme işlemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                finally { Enabled = true; }
            }
            else
            {
                Kisi kaydedilen;
                if (AkademisyenSecili)
                    kaydedilen = FormuAc(new AkademisyenFormu(akademisyenDeposu, veri.Tables["Bolum"], eski));
                else
                    kaydedilen = FormuAc(new OgrenciFormu(depo, veri.Tables["Bolum"], eski));
                if (kaydedilen == null) return;

                // Çok biçimlilik: değişkenin türü Kisi olsa da gerçek nesnenin override metodu çalışır.
                mesaj = kaydedilen.KimlikYaz() + (yeni ? " eklendi." : " güncellendi.");
            }
            OlcutleriDoldur(false);
            arama.Clear();
            MessageBox.Show(this, mesaj);
            await Yukle();
        }
        // Vazgeçildiğinde ana ekrana tamamlanmamış bir kayıt döndürmeyiz.
        private Kisi FormuAc<T>(KisiFormu<T> form) where T : Kisi
        {
            using (form)
                return form.ShowDialog(this) == DialogResult.OK ? form.Kaydedilen : null;
        }

        private async Task Yukle()
        {
            islemler.Enabled = yenile.Enabled = false;
            durum.Text = "LocalDB bağlantısı kuruluyor…";
            try
            {
                // SQL işlemi arka planda çalışır. await sonrasında tekrar arayüzdeyiz.
                var sonuc = await Task.Run(() => servis.Hazirla());
                if (IsDisposed) return;
                veri = sonuc;
                OlcutleriDoldur(true);
                KartlariYaz();
                Listele();
                durum.Text = "BGT331_University     /     Son güncelleme  " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception hata)
            {
                if (IsDisposed) return;
                // Bağlantı hatasında eski değerleri güncelmiş gibi sunmuyoruz.
                durum.Text = veri == null ? "Veriler alınamadı. Yenile ile tekrar deneyin."
                    : "Güncelleme başarısız. Son başarılı sorgu gösteriliyor.";
                MessageBox.Show(this, "LocalDB bağlantısını ve BGT331_University kurulumunu kontrol edin.\n\n"
                    + hata.GetBaseException().Message, "Veriler alınamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!IsDisposed) { yenile.Enabled = true; islemler.Enabled = veri != null; }
            }
        }

        private void Sec(int indis)
        {
            secim = indis;
            duzenle.Text = secim == 3 ? "Not gir / düzenle" : "Düzenle";
            duzenle.Width = secim == 3 ? 156 : 91;
            silDugmesi.Text = secim == 3 ? "Kaydı iptal et" : "Sil";
            silDugmesi.Width = secim == 3 ? 140 : 91;
            detay.Visible = secim == 0;
            islemler.Width = secim == 0 ? 394 : secim == 3 ? 462 : 355;
            ekle.Width = secim == 0 ? 92 : 145;
            ekle.Text = secim == 3 ? "+ Ders kaydı" : "+ " + basliklar[secim];
            OlcutleriDoldur(false);
            arama.Clear();
            KartlariYaz();
            Listele();
        }

        private void KartlariYaz()
        {
            for (int i = 0; i < kartlar.Length; i++)
            {
                // Bölüm kartı bölüm özetine, diğer kartlar detay listelerine gider.
                string sayi = veri == null ? "—" : veri.Tables[adlar[i]].Rows.Count.ToString();
                kartlar[i].Text = sayi + "\n" + basliklar[i];
                kartlar[i].BackColor = i == secim ? Bordo : Color.White;
                kartlar[i].ForeColor = i == secim ? Color.White : Lacivert;
            }
        }

        private void OlcutleriDoldur(bool koru)
        {
            bool ders = secim == 2;
            secici.Visible = ders || secim == 3;
            aciklama.Visible = !secici.Visible;
            string eski = koru ? olcut.Text : "";
            olcut.Items.Clear();
            kosullar = null;
            if (!secici.Visible || veri == null) return;

            // Her seçenek için etiketi ve satıra uygulanacak koşulu birlikte sakla.
            var liste = new System.Collections.Generic.List<Func<DataRow, bool>>();
            Action<string, Func<DataRow, bool>> ekleSecenek = (ad, kosul) =>
            {
                olcut.Items.Add(ad);
                liste.Add(kosul);
            };
            olcut.AccessibleName = ders ? "Ders filtresi" : "Öğrenci filtresi";
            ekleSecenek(ders ? "Tüm dersler" : "Tüm öğrenciler", r => true);
            if (ders)
            {
                var satirlar = veri.Tables["Acim"].Rows.Cast<DataRow>();
                foreach (string alan in new[] { "Bölüm", "Dönem", "Akademisyen" })
                {
                    // Yıl ve dönem ayrı alanlarda tutulsa da tek seçenek olarak gösterilir.
                    Func<DataRow, string> deger = r => alan == "Dönem"
                        ? (r["Yıl"] + " " + r[alan]).Trim() : r[alan].ToString();
                    foreach (string ad in satirlar.Select(deger).Where(x => x != "").Distinct().OrderBy(x => x))
                        ekleSecenek(alan + " · " + ad, r => deger(r) == ad);
                }
            }
            else
            {
                // İsimleri aynı olsa bile her öğrencinin sayısal anahtarı farklıdır.
                foreach (DataRow o in veri.Tables["Ogrenci"].Rows)
                    ekleSecenek(o["Numara"] + " · " + o["Ad"] + " " + o["Soyad"],
                        r => Equals(r["OgrenciId"], o["OgrenciId"]));
            }
            kosullar = liste.ToArray();
            olcut.SelectedIndex = Math.Max(0, olcut.Items.IndexOf(eski));
        }

        private void Listele()
        {
            if (veri == null) return;
            var kaynak = veri.Tables[secim == 2 ? "Acim" : adlar[secim]];
            var sonuc = kaynak.Clone();
            string metin = arama.Text.Trim();
            // Kullanıcı metni SQL'e gönderilmez. Görünür alanlarda bellekte arama yapılır.
            var alanlar = kaynak.Columns.Cast<DataColumn>().Where(c => !c.ColumnName.EndsWith("Id", StringComparison.Ordinal)).ToArray();
            var satirlar = kaynak.Rows.Cast<DataRow>();
            if (kosullar != null && olcut.SelectedIndex >= 0)
                satirlar = satirlar.Where(kosullar[olcut.SelectedIndex]);

            // "2026 Güz" aramasında her sözcük başka bir sütunda bulunabilir.
            var kelimeler = metin.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var satir in satirlar.Where(r => kelimeler.All(kelime => alanlar.Any(c =>
                r[c].ToString().IndexOf(kelime, StringComparison.CurrentCultureIgnoreCase) >= 0))))
                sonuc.ImportRow(satir);

            tablo.DataSource = null;
            tablo.DataSource = sonuc;
            if (secim == 2)
            {
                foreach (DataGridViewColumn sutun in tablo.Columns)
                {
                    if (sutun.Name.EndsWith("Id", StringComparison.Ordinal)) sutun.Visible = false;
                    else sutun.MinimumWidth = sutun.Name == "Kontenjan" ? 99 : 74;
                }
                tablo.Columns["Ders"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                tablo.Columns["Bölüm"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                tablo.Columns["Akademisyen"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            if (AkademisyenSecili)
            {
                tablo.Columns["AkademisyenId"].Visible = false;
                tablo.Columns["SicilNo"].HeaderText = "Sicil no";
                tablo.Columns["Dersler"].MinimumWidth = 160;
                tablo.Columns["Dersler"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            tablo.AutoSizeRowsMode = (AkademisyenSecili || secim == 2) ? DataGridViewAutoSizeRowsMode.AllCells : DataGridViewAutoSizeRowsMode.None;
            if (secim == 1)
            {
                tablo.Columns["OgrenciId"].Visible = false;
                tablo.Columns["KayitTarihi"].HeaderText = "Kayıt tarihi";
                tablo.Columns["KayitTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
                foreach (DataGridViewColumn c in tablo.Columns)
                    if (c.Visible) c.MinimumWidth = c.Name == "E-posta" ? 175 : 105;
            }
            // Kimlikler seçilen satırda kalır, kullanıcı yalnızca anlamlı sütunları görür.
            foreach (DataGridViewColumn c in tablo.Columns)
                if (c.Name.EndsWith("Id", StringComparison.Ordinal)) c.Visible = false;
            foreach (DataGridViewColumn kolon in tablo.Columns)
            {
                kolon.FillWeight = new[] { "Bölüm", "Ders", "Dersler", "Akademisyen", "E-posta", "Öğrenci" }.Contains(kolon.Name)
                    && kolon.ValueType == typeof(string) ? 220 : 90;
                if (kolon.ValueType == typeof(decimal)) kolon.DefaultCellStyle.Format = "N2";
            }
            // Gizli anahtarları atla ve ilk görünür hücreye odaklan.
            if (tablo.Rows.Count > 0)
            {
                var ilk = tablo.Columns.Cast<DataGridViewColumn>().First(c => c.Visible);
                tablo.CurrentCell = tablo.Rows[0].Cells[ilk.Index];
                tablo.Rows[0].Selected = true;
            }
            aciklama.Text = (secim == 0 ? "Bölümlere göre dağılım" : basliklar[secim] + " listesi")
                + "   /   " + sonuc.Rows.Count + " sonuç" + (secim == 3 ? "     ·     Vize %40, final %60" : "");
        }

        private void TabloyuBicimlendir()
        {
            // Bu ekran salt okunur. Kullanıcı tablo hücresinden yanlışlıkla veri silemez.
            tablo.Dock = DockStyle.Fill;
            tablo.ReadOnly = true;
            tablo.MultiSelect = false;
            tablo.AllowUserToAddRows = tablo.AllowUserToDeleteRows = false;
            tablo.RowHeadersVisible = tablo.EnableHeadersVisualStyles = false;
            tablo.BorderStyle = BorderStyle.None;
            tablo.BackgroundColor = Color.White;
            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.GridColor = Color.FromArgb(226, 231, 241);
            tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablo.RowTemplate.Height = 43;
            tablo.ColumnHeadersHeight = 42;
            tablo.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle {
                SelectionBackColor = Color.FromArgb(37, 54, 84), SelectionForeColor = Color.White,
                BackColor = Color.FromArgb(37, 54, 84), ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold), Padding = new Padding(6, 0, 0, 0) };
            tablo.DefaultCellStyle = new DataGridViewCellStyle {
                ForeColor = Lacivert, BackColor = Color.White, NullValue = "—",
                SelectionBackColor = Color.FromArgb(249, 230, 237), SelectionForeColor = Bordo,
                Padding = new Padding(6, 0, 0, 0) };
            tablo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 252);
        }

        private static Label Yazi(string metin, int boyut, Color renk)
        {
            return new Label { Text = metin, ForeColor = renk, Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", boyut, FontStyle.Bold) };
        }

        private static Button Dugme(string metin)
        {
            var dugme = new Button { Text = metin, Width = 134, ForeColor = Color.White,
                BackColor = Color.FromArgb(37, 54, 84), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            dugme.FlatAppearance.BorderSize = 0;
            return dugme;
        }
    }
}
