using System;
using System.Windows.Forms;
using UniversityManagement.Forms;

namespace UniversityManagement
{
    internal static class Program
    {
        // Windows Forms denetimlerini tek bir arayüz iş parçacığında başlatır.
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Veri kaynağı ve servisi başlangıçta birleştiriyoruz.
            var servis = new Services.PanoServisi(new DataAccess.SqlPanoKaynak());
            Application.Run(new AnaForm(servis, new DataAccess.SqlOgrenciDeposu(),
                new DataAccess.SqlAkademisyenDeposu(), new DataAccess.SqlKatalogDeposu(),
                new Services.DersKayitServisi(new DataAccess.SqlDersKayitDeposu()),
                new DataAccess.SqlNotDeposu()));
        }
    }
}
