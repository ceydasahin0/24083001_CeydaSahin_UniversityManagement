using System;
using System.Data;
using System.Linq;
using UniversityManagement.DataAccess;

namespace UniversityManagement.Services
{
    public sealed class DersKayitServisi
    {
        private readonly IDersKayitDeposu depo;

        public DersKayitServisi(IDersKayitDeposu depo)
        {
            this.depo = depo;
        }

        // Ekrandaki doluluk son yenilemeye aittir. SQL, kaydetme anında yeniden sayar.
        public int Doluluk(DataTable kayitlar, int acimId)
        {
            return kayitlar.Rows.Cast<DataRow>().Count(r => (int)r["AcimId"] == acimId);
        }

        public void Ata(DataRow ogrenci, DataRow acim)
        {
            if (ogrenci == null) throw new ArgumentException("Öğrenci seçin.");
            if (acim == null || acim.IsNull("AcimId"))
                throw new ArgumentException("Dönemi ve dersi seçin.");

            // DersId kataloğu, AcimId ise yıl ve dönemi belli olan dersi gösterir.
            depo.Ekle((int)ogrenci["OgrenciId"], (int)acim["AcimId"],
                Convert.ToInt32(acim["Yıl"]), (string)acim["Dönem"]);
        }

        public void Iptal(DataRow kayit)
        {
            if (kayit == null) throw new ArgumentException("Önce listeden bir ders kaydı seçin.");
            if (!kayit.IsNull("Vize") || !kayit.IsNull("Final"))
                throw new InvalidOperationException("Not girilmiş ders kaydı iptal edilemez.");
            depo.Iptal((int)kayit["KayitId"]);
        }
    }
}
