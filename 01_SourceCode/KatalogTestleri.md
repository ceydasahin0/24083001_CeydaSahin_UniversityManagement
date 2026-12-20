# Bölüm ve ders yönetimi • Doğrulama notları

Debug ve Release derlendi. Model ve ADO.NET testleri LocalDB üzerinde yürütüldü.
Deneme kayıtları için dış TransactionScope tamamlanmadı. Kimlik sayacı ilerleyebilir.

| Girdi veya işlem | Beklenen | Gerçekleşen |
|---|---|---|
| Boş bölüm kodu ve boş ad, ayrı denemeler | İkisi de reddedilir | Model ikisini de reddetti |
| 61 AKTS, 0 kontenjan, x dönemi, 0 bölüm ve 0 akademisyen | Beş ayrı ret | Model beşini de reddetti |
| KT99 bölümünü ekle ve adını Yeni yap | Yeni kimlik üretilir, ad değişir | Kimlik ve Yeni adı okundu |
| KT99 bölümüne KAT999 ekle | Bölümde bir ders | Özet bir ders gösterdi |
| Dersi 6 AKTS, akademisyen 2, Yaz, 32 kontenjan olarak güncelle | İki tablo güncellenir | Dört değer de eşleşti |
| Önce KAT999, ardından KT99 sil | Kayıtlar kalkar | Her iki sorgu da sıfır satır döndürdü |
| BGT ve BGT331 kodlarını yeniden kullan | Benzersizlik uyarıları | İki işlem de engellendi |
| Olmayan 999999 akademisyenine ders ekle | Açım başarısız olursa ders de kalmaz | İlişki uyarısı alındı ve KAT999 bulunamadı |
| BGT331 kontenjanını 1 yap | İki kaydın altına inmez | Kontenjan uyarısı alındı |
| Kayıtlı BGT331 dönemini Yaz yap | Dönem korunur | Değişiklik reddedildi |
| BGT331 ve BGT silme denemeleri | Bağlı kayıtlar korunur | İki işlem de engellendi |
| Test sonrası KT99 ve KAT999 sorgula | Geçici kayıt kalmaz | İki kayıt da yok |
| BGT seçip Detay aç | Yalnızca seçili bölüm | İki öğrenci ve BGT331 görüntülendi |
| BGT331 seçip Düzenle aç | Dönem ve akademisyen yüklensin | Deniz Kaya, 2026 Güz, 5 AKTS ve 25 kontenjan görüldü |

Arayüz kontrolünde düzenleme penceresi Vazgeç ile kapatıldı. Yazma testleri doğrudan depo metotlarıyla gerçekleştirildi.
