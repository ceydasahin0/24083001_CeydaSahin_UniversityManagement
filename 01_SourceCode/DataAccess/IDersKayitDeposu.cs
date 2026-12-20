namespace UniversityManagement.DataAccess
{
    // Bir kayıt, öğrenci ile belirli bir dönemde açılmış dersi eşleştirir.
    public interface IDersKayitDeposu
    {
        void Ekle(int ogrenciId, int acimId, int yil, string donem);
        void Iptal(int kayitId);
    }
}
