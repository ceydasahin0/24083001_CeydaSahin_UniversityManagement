using System.Data;

namespace UniversityManagement.DataAccess
{
    // Ana ekranın yalnızca okuma yeteneğine ihtiyacı var.
    // Bu sözleşme sayesinde testte SQL yerine örnek tablolar da verebiliriz.
    public interface IPanoKaynak
    {
        DataSet Oku();
    }
}
