# Kullanılan Promptlar

**Ortam:** VS Code 1.149 · GitHub Copilot Chat 0.77 · Copilot Free planı · Agent modu · Copilot Fusion modeli (gpt-6-luna) · Manual permissions (her terminal komutu onaya tabi)

Uygulamanın kodunun tamamı aşağıdaki dört prompt ile GitHub Copilot tarafından yazıldı. Proje iskeleti (`dotnet new console`, `dotnet new gitignore`) .NET şablon komutlarıyla oluşturuldu; `.gitignore` dosyasındaki `Data/` satırı elle eklendi (bkz. [deney-gunlugu.md](deney-gunlugu.md)).

| # | Saat | Prompt (özet) | Sonuç |
|---|------|---------------|-------|
| 1 | 09:17 | Modeller: AracDurumu, Arac, Gorev | 3 dosya, +32 satır, 9 adım / 14 sn. Kendiliğinden `dotnet build` çalıştırmak için izin istedi. 0 uyarı, 0 hata. İnceleme sonrası değişiklik gerekmedi. |
| 2 | 09:29 | Servisler: VeriDeposu, AracServisi ve iş kuralları | 2 dosya, +179 satır, 4 adım / 1 dk 3 sn, 0.5 kredi. 4 iş kuralı uygulandı; Türkçe karakter için JSON kodlayıcısını kendiliğinden ayarladı. |
| 3 | 09:38 | Türkçe konsol menüsü | Program.cs +198 satır, 6 adım / 33 sn. Boş girişi kendiliğinden doğruladı; kendiliğinden bir "smoke test" çalıştırdı. |
| 4 | 09:54 | Elle testte bulunan sorunların düzeltilmesi + örnek veri | 4 madde doğru yapıldı; `.gitignore` maddesi yapılmadığı hâlde yapıldı olarak raporlandı. İzole uçtan uca test kendiliğinden yazıldı. |

---

## Prompt 1 – Modeller

```
Bu bir C# .NET 10 konsol projesi. Models adında bir klasör oluştur ve içine şu dosyaları ekle:
- AracDurumu.cs: Musait, Gorevde, Bakimda değerlerine sahip bir enum.
- Arac.cs: Plaka, Marka, Model, Tur (string) ve Durum (AracDurumu) özelliklerine sahip bir sınıf. Durum varsayılan olarak Musait olsun.
- Gorev.cs: Id (int), Plaka, Surucu, GorevYeri (string), BaslangicTarihi (DateTime) ve BitisTarihi (DateTime?) özelliklerine sahip bir sınıf.
Namespace olarak AracTakipMerkezi.Models kullan. Şimdilik başka dosyaya dokunma.
```

## Prompt 2 – Servisler ve iş kuralları

```
Services adında bir klasör oluştur.
1) VeriDeposu.cs: System.Text.Json kullanarak araç listesini Data/araclar.json, görev listesini Data/gorevler.json dosyasına kaydeden ve okuyan bir sınıf. Dosya yoksa boş liste dönsün. JSON girintili yazılsın ve Türkçe karakterler bozulmasın.
2) AracServisi.cs: VeriDeposu'nu kullanan bir sınıf. Metotlar: TumAraclariGetir, AracEkle, GoreveAta, GoreviTamamla, BakimDurumunuDegistir.
İş kuralları:
- Aynı plaka iki kez eklenemez (büyük/küçük harf ve boşluk farkı önemsenmez).
- Yalnızca Musait durumdaki araç göreve atanabilir.
- Göreve atanan aracın durumu Gorevde olur; görev tamamlanınca BitisTarihi doldurulur ve araç Musait olur.
- Görevdeki araç bakıma alınamaz.
Kural ihlalinde anlaşılır Türkçe mesajla hata bildir. Program.cs'e henüz dokunma.
```

## Prompt 3 – Konsol menüsü

```
Program.cs dosyasını, AracServisi'ni kullanan Türkçe bir konsol menüsüyle değiştir:
1 - Araçları listele
2 - Araç ekle
3 - Aracı göreve ata
4 - Görevi tamamla
5 - Bakıma al / bakımdan çıkar
0 - Çıkış
Hatalı girişte program çökmesin, kullanıcıya uyarı versin. Türkçe karakterlerin düzgün görünmesi için Console.OutputEncoding'i UTF8 yap.
```

## Prompt 4 – Test sonrası düzeltmeler

```
Uygulamayı test ettim ve şu sorunları buldum, lütfen düzelt:
1) Plaka girildiği gibi kaydediliyor (ör. "99 tst 001"). Kaydederken plakayı standart biçime çevir: baştaki ve sondaki boşlukları sil, birden fazla boşluğu teke indir, büyük harfe çevir (ToUpperInvariant). Plaka karşılaştırma mantığı aynı kalsın.
2) Araç eklerken aynı plaka uyarısı ancak marka, model ve tür girildikten sonra geliyor. Plaka girilir girilmez kontrol et; kayıtlıysa diğer alanları sormadan uyar.
3) Görevleri listeleyen bir menü yok. Menüye "6 - Görevleri listele" ekle: görev no, plaka, sürücü, görev yeri, başlangıç ve bitiş tarihi; bitmemiş görevler "Devam ediyor" olarak gösterilsin.
4) Data/araclar.json yoksa ilk açılışta 5 örnek araç oluştur. Gerçek plaka kullanma; 99 TST 001 ile 99 TST 005 arası uydurma plakalar ve farklı araç türleri (kamyonet, binek, iş makinesi gibi) kullan.
5) Data klasörünü .gitignore dosyasına ekle.
Mevcut iş kurallarını bozma.
```

## Prompt stratejisi

- Her prompt yalnızca bir katmanı (model, servis, menü) istedi; böylece her adım ayrı derlenip test edilebildi.
- Veri yapısı ve iş kuralları promptta açıkça yazıldı; "Şimdilik başka dosyaya dokunma" gibi sınırlar konuldu.
- Dördüncü prompt, elle yapılan testin bulgularından oluşturuldu.
