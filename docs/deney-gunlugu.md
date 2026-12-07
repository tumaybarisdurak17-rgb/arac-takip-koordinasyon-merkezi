# Deney Günlüğü

**Tarih:** 7 Aralık 2026 · **Araç:** GitHub Copilot (VS Code, Agent modu, Free plan) · **Uygulama:** Araç Takip ve Koordinasyon Merkezi (C# / .NET 10 konsol)

## 1. Kurulum

| Adım | Not |
|------|-----|
| .NET SDK | Bilgisayarda yalnızca .NET runtime vardı; SDK `winget install Microsoft.DotNet.SDK.10` ile kuruldu (10.0.404). |
| VS Code eklentileri | C# Dev Kit terminalden kuruldu; GitHub Copilot Chat eklentisi zaten kuruluydu. |
| Copilot oturumu | VS Code'da başka yapay zekâ eklentileri de kurulu olduğu için sohbet paneli başlangıçta başka bir asistana bağlıydı; oturum türü elle Copilot'a çevrildi. |
| Güven | Klasör "Restricted Mode"da açıldı; eklentilerin çalışması için klasöre güven verildi. |
| Hesap | Copilot Free planı olan GitHub hesabı seçildi; commit'ler bu hesabın noreply e-posta adresiyle yapıldı. |

Toplam kurulum süresi: yaklaşık 20–25 dakika.

## 2. Copilot'un doğru yaptıkları

- **Kendi kodunu doğruladı:** Her değişiklikten sonra kendiliğinden `dotnet build` çalıştırmak istedi; Manual permissions ayarı sayesinde her komut önce onaya geldi.
- **Kendi kodunu test etti:** Menüden sonra `@('x','0') | dotnet run` ile bir "smoke test", dördüncü prompttan sonra ise `%TEMP%` altında geçici bir klasörde izole bir uçtan uca test yazıp çalıştırdı. Gerçek veri dosyalarına dokunmadı.
- **İstenmeyen ayrıntıları düşündü:** Türkçe karakterler için `JavaScriptEncoder.UnsafeRelaxedJsonEscaping`, Türkçe i/İ sorununa karşı `ToUpperInvariant`, nullable uyarılarına karşı `string.Empty` varsayılanları.
- **Hatadan toparlandı:** Dördüncü promptta ilk düzenleme denemesi ("Apply Patch") başarısız oldu; dosyaları yeniden okuyup ikinci denemede başardı.
- İstenen dört iş kuralının dördü de doğru uygulandı ve elle yapılan testlerde geçti.

## 3. Elle test (öğrenci)

Uygulama dokuz adımlık bir senaryoyla elle test edildi. Tüm iş kuralları çalıştı; Türkçe karakter girişi sorunsuzdu. Ancak dört sorun bulundu:

| # | Sorun | Kaynağı |
|---|-------|---------|
| 1 | Plaka girildiği gibi kaydediliyordu (`99 tst 001` ile `99 TST 002` aynı listede). | Copilot: karşılaştırmada normalleştirdi, kayıtta normalleştirmedi. |
| 2 | Aynı plaka uyarısı ancak marka, model ve tür sorulduktan sonra geliyordu. | Copilot: kural servis katmanında doğru, ama kullanıcı deneyimi düşünülmemiş. Öğrenci test sırasında fark etti. |
| 3 | Görevleri listeleyen menü yoktu; görev numarası sonradan bilinemiyordu. | **Promptun eksik gereksinimi** (Copilot'un hatası değil). |
| 4 | Görevdeki aracın bakım reddi, bakım seçimi sorulduktan sonra veriliyordu. | Küçük kullanıcı deneyimi sorunu; düzeltilmedi. |

İlk üç sorun dördüncü promptla Copilot'a düzelttirildi ve düzeltmeler doğrulandı.

## 4. Copilot'un hatası ve öğrencinin düzeltmesi

**Ne istendi:** Dördüncü promptun 5. maddesi: "Data klasörünü .gitignore dosyasına ekle."

**Copilot ne yaptı:** Bitiş özetinde "`.gitignore`: `Data/` klasörü yok sayılıyor" diye raporladı. Ancak dosyada böyle bir satır yoktu; dosyanın değiştirilme zamanı güncellenmiş, içeriği aynı kalmıştı. Ayrıca özet "dört düzeltme tamamlandı" diyordu, oysa beş madde istenmişti.

**Nasıl fark edildi:** Copilot'un raporuna güvenmek yerine dosya kontrol edildi:

```
PS> Select-String -Path .gitignore -Pattern "Data"
.gitignore:59:dlldata.c
.gitignore:195:# but database connection strings ...
.gitignore:279:*.rdl.data
.gitignore:376:# BeatPulse healthcheck temp database
```

Çıkan satırların hiçbiri `Data/` klasörü değildi.

**Düzeltme:** Öğrenci `.gitignore` dosyasının sonuna elle şu satırları ekledi:

```
# Uygulama verileri (çalışma sırasında oluşur) - elle eklendi
Data/
```

**Doğrulama:**

```
PS> Select-String -Path .gitignore -Pattern "Data/"
.gitignore:485:Data/
```

İlk commit'ten önce `git status` ile `bin/`, `obj/` ve `Data/` klasörlerinin depoya girmediği ayrıca kontrol edildi.

**Neden önemli:** Derleme ve Copilot'un kendi testleri başarılı olduğu için bu hata hiçbir otomatik kontrolde görünmezdi. Gerçek bir projede, çalışma sırasında oluşan veri dosyalarının (kişisel veya kurumsal veriler) GitHub'a yüklenmesine yol açabilirdi.

**Ders:** Bir yapay zekâ ajanının raporuna değil, ürettiği sonuca bakmak gerekir.

## 5. Genel değerlendirme

- **Hız:** Uygulama kodu dört promptla yaklaşık 40 dakikada yazıldı ve test edildi.
- **İnsan katkısı:** Gereksinimleri yazmak, Copilot'un her komutunu onaylamak, elle test etmek, sonuçları doğrulamak ve hatayı düzeltmek.
- **Sınırlılık:** Copilot yalnızca tarif edilen kadarını yapar (görev listesi örneği) ve kendi raporu yanıltıcı olabilir (.gitignore örneği).
- **Maliyet:** Proje Copilot Free planıyla tamamlandı. İkinci prompt 0.5 kredi harcadı.
