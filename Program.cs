using System.Text;
using System.Text.Json;
using AracTakipMerkezi.Models;
using AracTakipMerkezi.Services;

Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

var aracServisi = new AracServisi(new VeriDeposu());
var devam = true;

try
{
    aracServisi.TumAraclariGetir();
}
catch (IOException ex)
{
    Console.WriteLine($"Araç verileri başlatılamadı: {ex.Message}");
}
catch (JsonException ex)
{
    Console.WriteLine($"Araç verileri okunamadı: {ex.Message}");
}

while (devam)
{
    Console.WriteLine();
    Console.WriteLine("=== Araç Takip Merkezi ===");
    Console.WriteLine("1 - Araçları listele");
    Console.WriteLine("2 - Araç ekle");
    Console.WriteLine("3 - Aracı göreve ata");
    Console.WriteLine("4 - Görevi tamamla");
    Console.WriteLine("5 - Bakıma al / bakımdan çıkar");
    Console.WriteLine("6 - Görevleri listele");
    Console.WriteLine("0 - Çıkış");
    Console.Write("Seçiminiz: ");

    var secim = Console.ReadLine();
    if (secim is null)
    {
        break;
    }

    try
    {
        switch (secim.Trim())
        {
            case "1":
                AraclariListele();
                break;
            case "2":
                AracEkle();
                break;
            case "3":
                AraciGoreveAta();
                break;
            case "4":
                GoreviTamamla();
                break;
            case "5":
                BakimDurumunuDegistir();
                break;
            case "6":
                GorevleriListele();
                break;
            case "0":
                devam = false;
                break;
            default:
                Console.WriteLine("Geçersiz seçim. Lütfen menüdeki seçeneklerden birini girin.");
                break;
        }
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"İşlem yapılamadı: {ex.Message}");
    }
    catch (IOException ex)
    {
        Console.WriteLine($"Dosya işlemi sırasında hata oluştu: {ex.Message}");
    }
    catch (JsonException ex)
    {
        Console.WriteLine($"Kayıtlı veriler okunamadı: {ex.Message}");
    }
}

void AraclariListele()
{
    var araclar = aracServisi.TumAraclariGetir();
    if (araclar.Count == 0)
    {
        Console.WriteLine("Kayıtlı araç bulunmuyor.");
        return;
    }

    Console.WriteLine();
    foreach (var arac in araclar)
    {
        Console.WriteLine($"{arac.Plaka} | {arac.Marka} {arac.Model} | {arac.Tur} | {DurumAdi(arac.Durum)}");
    }
}

void AracEkle()
{
    var plaka = GerekliMetinOku("Plaka: ");
    if (aracServisi.PlakaKayitliMi(plaka))
    {
        Console.WriteLine("Bu plakaya sahip bir araç zaten kayıtlı.");
        return;
    }

    var arac = new Arac
    {
        Plaka = plaka,
        Marka = GerekliMetinOku("Marka: "),
        Model = GerekliMetinOku("Model: "),
        Tur = GerekliMetinOku("Tür: ")
    };

    aracServisi.AracEkle(arac);
    Console.WriteLine("Araç başarıyla eklendi.");
}

void AraciGoreveAta()
{
    var plaka = GerekliMetinOku("Göreve atanacak aracın plakası: ");
    var surucu = GerekliMetinOku("Sürücü: ");
    var gorevYeri = GerekliMetinOku("Görev yeri: ");

    var gorev = aracServisi.GoreveAta(plaka, surucu, gorevYeri);
    Console.WriteLine($"Araç göreve atandı. Görev numarası: {gorev.Id}");
}

void GoreviTamamla()
{
    var gorevId = TamSayiOku("Tamamlanacak görev numarası: ");
    aracServisi.GoreviTamamla(gorevId);
    Console.WriteLine("Görev tamamlandı, araç müsait duruma alındı.");
}

void BakimDurumunuDegistir()
{
    var plaka = GerekliMetinOku("Araç plakası: ");
    Console.WriteLine("1 - Bakıma al");
    Console.WriteLine("2 - Bakımdan çıkar");
    var secim = SecimOku("Seçiminiz: ", "1", "2");

    aracServisi.BakimDurumunuDegistir(plaka, bakimda: secim == "1");
    Console.WriteLine(secim == "1" ? "Araç bakıma alındı." : "Araç bakımdan çıkarıldı.");
}

void GorevleriListele()
{
    var gorevler = aracServisi.TumGorevleriGetir();
    if (gorevler.Count == 0)
    {
        Console.WriteLine("Kayıtlı görev bulunmuyor.");
        return;
    }

    Console.WriteLine();
    foreach (var gorev in gorevler)
    {
        var baslangic = gorev.BaslangicTarihi.ToString("dd.MM.yyyy HH:mm");
        var bitis = gorev.BitisTarihi?.ToString("dd.MM.yyyy HH:mm") ?? "Devam ediyor";
        Console.WriteLine(
            $"Görev no: {gorev.Id} | Plaka: {gorev.Plaka} | Sürücü: {gorev.Surucu} | " +
            $"Görev yeri: {gorev.GorevYeri} | Başlangıç: {baslangic} | Bitiş: {bitis}");
    }
}

string GerekliMetinOku(string istem)
{
    while (true)
    {
        Console.Write(istem);
        var deger = Console.ReadLine();
        if (deger is null)
        {
            throw new InvalidOperationException("Girdi alınamadı.");
        }

        if (!string.IsNullOrWhiteSpace(deger))
        {
            return deger.Trim();
        }

        Console.WriteLine("Bu alan boş bırakılamaz.");
    }
}

int TamSayiOku(string istem)
{
    while (true)
    {
        Console.Write(istem);
        var deger = Console.ReadLine();
        if (deger is null)
        {
            throw new InvalidOperationException("Girdi alınamadı.");
        }

        if (int.TryParse(deger, out var sayi))
        {
            return sayi;
        }

        Console.WriteLine("Lütfen geçerli bir tam sayı girin.");
    }
}

string SecimOku(string istem, params string[] gecerliSecenekler)
{
    while (true)
    {
        Console.Write(istem);
        var secim = Console.ReadLine();
        if (secim is null)
        {
            throw new InvalidOperationException("Girdi alınamadı.");
        }

        secim = secim.Trim();
        if (gecerliSecenekler.Contains(secim))
        {
            return secim;
        }

        Console.WriteLine("Geçersiz seçim. Lütfen 1 veya 2 girin.");
    }
}

string DurumAdi(AracDurumu durum)
{
    return durum switch
    {
        AracDurumu.Musait => "Müsait",
        AracDurumu.Gorevde => "Görevde",
        AracDurumu.Bakimda => "Bakımda",
        _ => durum.ToString()
    };
}
