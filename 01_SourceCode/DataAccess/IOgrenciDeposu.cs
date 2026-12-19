using System.Data;
using UniversityManagement.Models;

namespace UniversityManagement.DataAccess
{
    // Okuma işini pano üstlenir. Bu arayüz yalnızca öğrenci değişikliklerini tanımlar.
    public interface IOgrenciDeposu
    {
        void Ekle(Ogrenci yeni);
        void Guncelle(DataRow onceki, Ogrenci yeni);
        void Sil(DataRow onceki);
    }
}
