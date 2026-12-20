using UniversityManagement.Models;

namespace UniversityManagement.DataAccess
{
    // Yeni kayıtta kimlik verilmez. Güncellemede kod değişse bile kalıcı kimlik aynı kalır.
    public interface IKatalogDeposu
    {
        void BolumKaydet(Bolum bolum, int? id);
        void BolumSil(int id);
        void DersKaydet(Ders ders, int? id, int? acimId);
        void DersSil(int id);
    }
}
