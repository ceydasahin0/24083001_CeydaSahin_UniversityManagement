using System.Drawing;
using System.Windows.Forms;
using UniversityManagement.Models;

namespace UniversityManagement.Forms
{
    public sealed class NotFormu : Form
    {
        private readonly NumericUpDown vize = NotKutusu(32);
        private readonly NumericUpDown final = NotKutusu(246);
        private readonly Label sonuc = new Label();

        public NotFormu()
        {
            Text = "Üniversite  •  Not önizleme";
            Font = new Font("Segoe UI", 11);
            BackColor = Color.White;
            ForeColor = Color.FromArgb(25, 48, 74);
            ClientSize = new Size(460, 300);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            Baslik("Ders başarı puanı", 32, 22, 18);
            // Ekrandaki yüzdeler ile hesaplama aynı sabitlerden beslenir.
            Baslik($"Vize  ·  {SinavNotu.VizeAgirligi:P0}", 32, 83, 11);
            Baslik($"Final  ·  {SinavNotu.FinalAgirligi:P0}", 246, 83, 11);
            Controls.AddRange(new Control[] { vize, final, sonuc });
            sonuc.SetBounds(32, 171, 396, 62);
            sonuc.TextAlign = ContentAlignment.MiddleCenter;
            sonuc.Font = new Font(Font.FontFamily, 16, FontStyle.Bold);
            sonuc.BackColor = Color.FromArgb(223, 246, 240);
            sonuc.ForeColor = Color.FromArgb(8, 96, 82);
            Baslik("Önizleme • Öğrenci kaydına yazılmaz.", 32, 250, 10);

            // Her iki kutu aynı olayı kullanır. Hesaplama kodunu tekrarlamayız.
            vize.ValueChanged += (sender, e) => Goster();
            final.ValueChanged += (sender, e) => Goster();
            Goster();
        }

        private static NumericUpDown NotKutusu(int x)
        {
            return new NumericUpDown { Left = x, Top = 116, Width = 182, Minimum = 0, Maximum = 100 };
        }

        private void Baslik(string metin, int x, int y, int boyut)
        {
            Controls.Add(new Label { AutoSize = true, Text = metin, Left = x, Top = y,
                Font = new Font(Font.FontFamily, boyut, FontStyle.Bold) });
        }

        private void Goster()
        {
            // Form yalnızca girdileri alır ve modelden gelen puanı biçimlendirir.
            var notlar = new SinavNotu((int)vize.Value, (int)final.Value);
            sonuc.Text = $"Başarı puanı   {notlar.BasariPuani:N2} / 100";
        }
    }
}
