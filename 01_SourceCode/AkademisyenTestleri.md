# Akademisyen modülü testleri

LocalDB üzerinde geçici TEST-9199 kaydı kullanıldı. Yazma işlemleri TransactionScope ile geri alındı. Kimlik sayacında boşluk oluşabilir.

| İşlem | Beklenen | Gerçekleşen |
|---|---|---|
| Kisi dizisindeki iki nesnede KimlikYaz çağır | Türe göre sicil ve öğrenci numarası | Sicil etiketi ve 001 görüldü |
| Boş sicil, A#, Ad1, a@, bölüm 0 | Her geçersiz girdi reddedilir | Beşi de reddedildi |
| Çağla Çetin ekle | Yeni satır okunur | Çağla okundu |
| Adı Mine, bölümü 2 yap | İki alan değişir | Mine ve 2 okundu |
| Eski verilerle sil | Çakışma engellenir | Değişiklik uyarısı |
| Güncel test satırını sil | Sıfır eşleşme | Sıfır eşleşme |
| Sicili ve e-postayı ayrı ayrı tekrar kullan | İki deneme de reddedilir | İki benzersizlik uyarısı |
| BGT331 ilişkili A01 kaydını silmeyi dene | İlişki korunur | Ders bağlantısı görüldü ve silme engellendi |
| İşlemleri geri al | Test sicili bulunmaz | Sıfır eşleşme |
| Listeyi açıp ilk satırda Düzenle | A02 ve bölümü görünür | İlk denemede seçim uyarısı çıktı. Gizli anahtar sona alındı ve seçilen satır kullanıldı. Tekrarda A02 ve Yönetim Bilişim Sistemleri görüntülendi. |

Yazma ve doğrulama denemeleri model ve veri erişim katmanında yapıldı. Arayüzde liste, düzenleme alanları ve vazgeçme kontrol edildi. Öğrenci testleri de ortak modele geçişten sonra geçti.
