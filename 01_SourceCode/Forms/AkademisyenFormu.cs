using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using UniversityManagement.DataAccess;
using UniversityManagement.Models;

namespace UniversityManagement.Forms
{
    // Ortak form görünümü ve kaydetme akışını üstlenir.
    public sealed class AkademisyenFormu : KisiFormu<Akademisyen>
    {
        public AkademisyenFormu(IAkademisyenDeposu depo, DataTable bolumler, DataRow eski)
            : base(depo.Ekle, depo.Guncelle, bolumler, eski, false) { }

        // Her form kendi modelini üretir. Kurallar modelin kurucusunda denetlenir.
        protected override Akademisyen Olustur(string no, string ad, string soyad, string posta,
            int bolum, string telefon, DateTime tarih)
        {
            return new Akademisyen(no, ad, soyad, posta, bolum);
        }
    }
}
