using System.Data;
using UniversityManagement.Models;

namespace UniversityManagement.DataAccess
{
    // Form, SQL komutlarını değil yalnızca bu üç işlemi bilir.
    public interface IAkademisyenDeposu
    {
        void Ekle(Akademisyen kisi);
        void Guncelle(DataRow eski, Akademisyen kisi);
        void Sil(DataRow eski);
    }
}
