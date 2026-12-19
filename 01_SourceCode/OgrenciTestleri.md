# Öğrenci modülü testleri

Release sürümündeki Ogrenci ve SqlOgrenciDeposu sınıfları LocalDB üzerinde denendi. Testler TransactionScope içinde yürütüldü ve kalıcı kayıt bırakmadan geri alındı. SQL Server otomatik kimlik sayacında boşluk oluşabilir.

| Girdi veya işlem | Beklenen | Gözlenen |
|---|---|---|
| 1a öğrenci numarası | Reddedilir | Model reddetti |
| Yalnızca boşluktan oluşan ad | Reddedilir | Model reddetti |
| a@ e-posta adresi | Reddedilir | Model reddetti |
| 123 telefon numarası | Reddedilir | Model reddetti |
| Yarının tarihi | Reddedilir | Model reddetti |
| Bölüm seçilmemesi (0) | Reddedilir | Model reddetti |
| 00123456789991 numaralı İpek O'Neil ekle | Baştaki sıfırlar korunur | Aynı numarayla İpek okundu |
| Adı Ada, bölümü 2 yap | İki alan değişir | Ada ve 2 okundu |
| Güncelleme öncesindeki değerlerle sil | İşlem engellenir | Eski kayıt uyarısı alındı |
| Güncel geçici öğrenciyi sil | Listeden kalkar | Aynı numara için sıfır satır |
| Aynı numarayı iki kez ekle | İkinci kayıt engellenir | Numara zaten kayıtlı uyarısı alındı |
| Ders kaydı bulunan 20260001 numaralı öğrenciyi silmeyi dene | İlişki korunur | Ders kaydı uyarısı alındı |
| İşlemler geri alındıktan sonra tekrar sorgula | Deneme öğrencisi yok | Deneme numarası bulunamadı, ekranda üç öğrenci var |

Arayüz kontrolünde Öğrenci kartından liste açıldı. 20260002 numaralı satırın yedi alanı Düzenle formuna doğru aktarıldı. Vazgeç ile listeye dönüldü. SQL yazma testleri doğrudan veri erişim katmanından yapıldı.
