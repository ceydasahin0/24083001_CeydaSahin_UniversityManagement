using UniversityManagement.Models;

namespace UniversityManagement.DataAccess
{
    public interface INotDeposu
    {
        // Önceki değer yoksa ilk giriş, varsa aynı ders kaydına güncelleme yapılır.
        void Kaydet(int kayitId, SinavNotu onceki, SinavNotu yeni);
    }
}
