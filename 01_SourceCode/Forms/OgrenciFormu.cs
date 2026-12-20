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
    public sealed class OgrenciFormu : KisiFormu<Ogrenci>
    {
        public OgrenciFormu(IOgrenciDeposu depo, DataTable bolumler, DataRow eski)
            : base(depo.Ekle, depo.Guncelle, bolumler, eski, true) { }

        // Her form kendi modelini üretir. Kurallar modelin kurucusunda denetlenir.
        protected override Ogrenci Olustur(string no, string ad, string soyad, string posta,
            int bolum, string telefon, DateTime tarih)
        {
            return new Ogrenci(no, ad, soyad, posta, telefon, tarih, bolum);
        }
    }
}
