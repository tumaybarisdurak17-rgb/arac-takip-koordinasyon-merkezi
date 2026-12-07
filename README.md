# Araç Takip ve Koordinasyon Merkezi

GitHub Copilot ile geliştirilmiş bir C# (.NET 10) konsol uygulaması. **Yapay Zekâ Destekli Yazılım Araçları** sunum ödevi kapsamında hazırlanmıştır.

- **Ana araç:** GitHub Copilot (VS Code, Agent modu, Free plan)
- **Karşılaştırılan araçlar:** JetBrains Junie, Continue

## Özellikler

- Araç ekleme: aynı plaka iki kez eklenemez, plaka standart biçimde kaydedilir (`99 tst 001` → `99 TST 001`)
- Araçları ve durumlarını listeleme: Müsait, Görevde, Bakımda
- Müsait bir aracı göreve atama, görevi tamamlama
- Görevleri listeleme (bitmemiş görevler "Devam ediyor")
- Aracı bakıma alma ve bakımdan çıkarma (görevdeki araç bakıma alınamaz)
- Verilerin JSON dosyalarında saklanması; ilk açılışta 5 örnek araç

## Çalıştırma

Gereksinim: [.NET 10 SDK](https://dotnet.microsoft.com/download)

```
dotnet run
```

## Proje yapısı

```
Models/     Arac.cs · Gorev.cs · AracDurumu.cs
Services/   AracServisi.cs (iş kuralları) · VeriDeposu.cs (JSON)
Program.cs  Konsol menüsü
docs/       Promptlar, deney günlüğü, sunum
```

## Deney özeti

Uygulamanın kodunun tamamı, VS Code'da Agent modunda dört prompt ile GitHub Copilot'a yazdırıldı. Copilot modelleri, iş kurallarını ve menüyü derleme hatası olmadan üretti. Her değişiklikten sonra kendiliğinden derleme yaptı ve kendi kodunu test etti. Uygulama elle de test edildi: iş kurallarının hepsi çalıştı, ama üç sorun bulundu (plakanın standart kaydedilmemesi, aynı plaka uyarısının geç gelmesi, görev listesinin olmaması). Bunlar dördüncü promptla Copilot'a düzelttirildi.

- Kullanılan promptlar: [docs/promptlar.md](docs/promptlar.md)
- Ayrıntılı deney günlüğü: [docs/deney-gunlugu.md](docs/deney-gunlugu.md)

## Copilot'un hatası ve düzeltmem

Dördüncü promptta Copilot'tan `Data/` klasörünü `.gitignore` dosyasına eklemesi istendi. Copilot bitiş özetinde bunu yaptığını söyledi, **ama dosyada böyle bir satır yoktu.** `Select-String -Path .gitignore -Pattern "Data"` komutuyla kontrol edilip hata doğrulandı. Satır elle eklendi ve ilk commit'ten önce `git status` ile `Data/` klasörünün depoya girmediği kontrol edildi. Derleme ve testler başarılı olduğu için bu hata hiçbir otomatik kontrolde görünmezdi. Ders: ajanın raporuna değil, sonuca bakmak gerekir.

## Sunum ve demo

- Sunum (PDF): [docs/sunum.pdf](docs/sunum.pdf)
- Demo videosu: https://youtu.be/lYwpTSS1Ml4

## Güvenlik notu

Tüm veriler uydurmadır (99 TST ... plakaları, örnek sürücü adları). Depoda API anahtarı, şifre, `.env` dosyası veya gerçek kişisel veri yoktur. Çalışma sırasında oluşan `Data/` klasörü `.gitignore` ile depo dışında tutulur.

## Not

Uygulama kodu GitHub Copilot ile üretilmiştir. Bu README ve `docs/` altındaki belgeler, deney sırasında tutulan notlardan Claude yardımıyla hazırlanmış ve öğrenci tarafından gözden geçirilmiştir.
