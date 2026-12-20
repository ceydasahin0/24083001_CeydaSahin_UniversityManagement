# Üniversite Öğrenci ve Ders Yönetim Sistemi

**Ceyda Şahin · Okul numarası bekleniyor · BGT331 · .NET Programlama - I · Güz 2026**

GitHub · Henüz yayımlanmadı. Planlanan depo adı OgrenciNo_CeydaSahin_UniversityManagement

Windows Forms uygulaması öğrenciyi belirli bir dönemde açılan derse bağlar. Kontenjan, mükerrer kayıt ve not kontrolleri aynı kayıt üzerinde yürütülür. Sistem yerel bileşenler kurulduğunda çevrimdışı çalışır.

## Kurulum

1. ZIP'i bir klasöre tamamen çıkarın. Windows üzerinde .NET Framework 4.8 ve SQL Server Express LocalDB bulunmalıdır. Test ortamında Visual Studio Community 18, C# ve SQL Server 2025 LocalDB 17.00.4025 kullanıldı.
2. Varsayılan LocalDB örneğinde **03_Database/VeritabaniKur.exe** dosyasını çalıştırın. Aynı klasördeki **Database_Setup.sql** betiğini çalıştırır. “7 tablo doğrulandı” mesajını bekleyin. İlk kurulum 3 öğrenci, 2 ders, 3 ders kaydı ve 2 not oluşturur. Mevcut kurulumda örnekleri tekrar eklemez.
3. Elle kurmak için Visual Studio'da **Görünüm → SQL Server Nesne Gezgini** yolunu açın. Windows kimlik doğrulaması ile `(localdb)\MSSQLLocalDB` sunucusuna bağlanın. `master` üzerinde yeni sorguda SQL dosyasının tamamını `GO` ayraçlarıyla çalıştırın. Veritabanlarını yenileyin. İki kurulum yönteminden biri yeterlidir.
4. **02_Application/UniversityManagement.exe** dosyasını yanındaki `.exe.config` ile birlikte kullanın. Başka SQL Server örneği kullanacaksanız önce 3. adımı o sunucuda yapın. Kaynakta `01_SourceCode/App.config`, hazır uygulamada `02_Application/UniversityManagement.exe.config` içindeki `Universite` ayarının `Data Source` bölümünü değiştirin. `Initial Catalog=BGT331_University` ve `Integrated Security=True` kullanılır. Kurulum hesabı veritabanı oluşturabilmelidir.
5. Derleme için Visual Studio'da .NET masaüstü geliştirme iş yükü ve .NET Framework 4.8 hedefleme paketi gerekir. `01_SourceCode/UniversityManagement.sln` çözümünü açın. **Derle → Çözümü Derle**, ardından **F5** ile çalıştırın. Harici ORM veya NuGet paketi gerekmez.

## Kullanım

- **Bölüm** kartında satır seçip **Detay** ile bölümün öğrenci ve derslerini açın.
- **Öğrenci** ve **Akademisyen** kartlarından ekleme, düzenleme, arama ve silme yapılır. Başka tablolara bağlı kayıtlar korunur.
- **Ders** kartında bölüm, dönem veya akademisyen filtresi seçin. Ara kutusuna `2026 Güz` yazın. Aramayı sıfırlamak için kutuyu temizleyip tüm dersleri seçin.
- **Aktif ders kaydı → + Ders kaydı** ile öğrenci, dönem ve ders seçin. Yalnızca not girilmemiş kaydı iptal edebilirsiniz.
- **Aktif ders kaydı** içinde bir öğrenciyi filtreleyin. İlgili satırda **Not gir / düzenle** ile 0–100 arasında iki tam sayı girin. Başarı puanı vizenin %40'ı ve finalin %60'ıdır. Üstteki **Not hesapla** yalnızca önizlemedir.
- **Başarı raporu** kayıt bulunan her ders açılışında kayıt sayısı, notu girilen kişi sayısı, ortalama ve en yüksek puanı gösterir. Başka oturumdaki değişiklikler için **Yenile** düğmesini kullanın.

## Dosyalar

| Konum | Görev |
| --- | --- |
| 01_SourceCode/Models | Kişi, öğrenci, akademisyen, bölüm, ders ve sınav kuralları |
| 01_SourceCode/Forms | Formlar ve kullanıcı olayları |
| 01_SourceCode/Services | Ders kaydı, pano ve LINQ raporları |
| 01_SourceCode/DataAccess | ADO.NET depoları ve arayüzler |
| 02_Application | Derlenmiş uygulama ve bağlantı ayarı |
| 03_Database | SQL şeması, başlangıç verileri ve kurulum aracı |
| 04_Report | Teknik rapor ve test sonuçları |
| 05_GitHub | Depo bilgisi ve README kopyası |
| screenshots | Çalışan uygulamadan alınan görüntüler |

## Ekran görüntüleri

![Şekil 1](../screenshots/01-ozet.jpg)

**Şekil 1.** Bölüm özeti öğrenci, ders ve kayıt sayılarını bölüm ortalamasıyla birlikte gösterir.

![Şekil 2](../screenshots/02-ogrenci.jpg)

**Şekil 2.** Öztürk soyadı arandığında yalnızca eşleşen öğrenci listelenir.

![Şekil 3](../screenshots/03-ders.jpg)

**Şekil 3.** 2026 Güz araması iki bölümün aynı dönemde açılan derslerini getirir.

![Şekil 4](../screenshots/04-kayit.jpg)

**Şekil 4.** Emre Çelik aynı dönem için BGT331 dersine kayıtlıdır. İkinci kayıt engellenir.

![Şekil 5](../screenshots/05-not.jpg)

**Şekil 5.** Vize 50 ve final 80 olduğunda başarı puanı 68,00 olarak hesaplanır.

![Şekil 6](../screenshots/06-rapor.jpg)

**Şekil 6.** YBS201 ve BGT331 ortalamaya göre sıralanır. Notu eksik kayıt ortalamaya girmez.

## Kaynak ve araçlar

Kapsam BGT331 final projesi teknik şartnamesine dayanır. Kodlama, test ve belgelendirmede OpenAI Codex desteği kullanıldı. Görseller uygulamanın çalışan yerel sürümünden alındı.
