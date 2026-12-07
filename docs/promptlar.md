# Kullanılan Promptlar

Ortam: VS Code 1.149 · GitHub Copilot Chat 0.77 · Copilot Free · Agent modu · Copilot Fusion · Manual permissions

| # | Saat | Prompt (özet) | Sonuç |
|---|------|---------------|-------|
| 1 | 09:17 | Models: AracDurumu, Arac, Gorev | 3 dosya, +32 satır, 9 adım / 14 sn. Copilot kendiliğinden `dotnet build` önerdi (izin istedi). 0 uyarı, 0 hata. Kod incelendi, değişiklik gerekmedi. |

## Prompt 1 – Modeller
Bu bir C# .NET 10 konsol projesi. Models adında bir klasör oluştur ve içine şu dosyaları ekle:
- AracDurumu.cs: Musait, Gorevde, Bakimda değerlerine sahip bir enum.
- Arac.cs: Plaka, Marka, Model, Tur (string) ve Durum (AracDurumu) özelliklerine sahip bir sınıf. Durum varsayılan olarak Musait olsun.
- Gorev.cs: Id (int), Plaka, Surucu, GorevYeri (string), BaslangicTarihi (DateTime) ve BitisTarihi (DateTime?) özelliklerine sahip bir sınıf.
Namespace olarak AracTakipMerkezi.Models kullan. Şimdilik başka dosyaya dokunma.