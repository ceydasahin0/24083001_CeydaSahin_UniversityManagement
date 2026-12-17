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
            Application.Run(new NotFormu());
        }
    }
}
