# Ders kayıt testleri

Release uygulamasının servis ve ADO.NET sınıfları LocalDB üzerinde çalıştırıldı. ZZK-719 kodlu tek kişilik geçici ders ayrı TransactionScope denemelerinde oluşturuldu. Denemeler kalıcı veri bırakmadan geri alındı. Otomatik kimliklerde boşluk oluşabilir.

| İşlem | Beklenen | Gerçekleşen |
|---|---|---|
| Öğrenci seçmeden ata | Reddedilir | Öğrenci seçimi uyarısı |
| Ders açımı seçmeden ata | Reddedilir | Dönem ve ders seçimi uyarısı |
| Notlu kaydı servisten iptal et | Korunur | İptal reddedildi |
| Notlu kaydı doğrudan depodan iptal et | Korunur | SQL reddetti |
| İlk öğrenciyi boş derse kaydet | 1 kayıt | Doğru öğrenci ve 1 kayıt okundu |
| Notsuz kaydı iptal et | 0 kayıt | 0 kayıt okundu |
| İptalden sonra ikinci öğrenciyi ata | Yer kullanılabilir | 1 kayıt okundu |
| Aynı öğrenci ve açımı tekrarla | Tekrar uyarısı | Zaten kayıtlı uyarısı |
| Dolu derse farklı öğrenci ata | Kontenjan uyarısı | Ders dolu uyarısı |
| Güz açımına Yaz bilgisi gönder | Eski seçim reddedilir | Dönem değişti uyarısı |
| Aynı kaydı tekrar iptal et | Başarı bildirilmez | Kayıt bulunamadı uyarısı |
| Test sonu sorgusu | İlk sayı ve notlu kayıt korunur, geçici ders kalmaz | Üç koşul doğrulandı |

Arayüzde aktif kayıt listesi ve yeni kayıt formu açıldı. 2026 Güz için BGT331 ve YBS201 listelendi. Eksik seçimde kayıt düğmesi pasifti. Yazma kontrolleri doğrudan servis ve depo üzerinden yapıldı. Eşzamanlı yük testi yapılmadı.
