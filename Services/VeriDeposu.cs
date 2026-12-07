using System.Text.Encodings.Web;
using System.Text.Json;
using AracTakipMerkezi.Models;

namespace AracTakipMerkezi.Services;

public class VeriDeposu
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _araclarDosyaYolu;
    private readonly string _gorevlerDosyaYolu;

    public VeriDeposu(string veriKlasoru = "Data")
    {
        _araclarDosyaYolu = Path.Combine(veriKlasoru, "araclar.json");
        _gorevlerDosyaYolu = Path.Combine(veriKlasoru, "gorevler.json");
    }

    public List<Arac> AraclariGetir()
    {
        if (!File.Exists(_araclarDosyaYolu))
        {
            List<Arac> ornekAraclar =
            [
                new() { Plaka = "99 TST 001", Marka = "Örnek", Model = "Panelvan", Tur = "Kamyonet" },
                new() { Plaka = "99 TST 002", Marka = "Örnek", Model = "Sedan", Tur = "Binek" },
                new() { Plaka = "99 TST 003", Marka = "Örnek", Model = "Ekskavatör", Tur = "İş makinesi" },
                new() { Plaka = "99 TST 004", Marka = "Örnek", Model = "Ağır hizmet", Tur = "Kamyon" },
                new() { Plaka = "99 TST 005", Marka = "Örnek", Model = "Yolcu", Tur = "Minibüs" }
            ];
            AraclariKaydet(ornekAraclar);
            return ornekAraclar;
        }

        return Oku<Arac>(_araclarDosyaYolu);
    }

    public void AraclariKaydet(IEnumerable<Arac> araclar)
    {
        Kaydet(_araclarDosyaYolu, araclar);
    }

    public List<Gorev> GorevleriGetir()
    {
        return Oku<Gorev>(_gorevlerDosyaYolu);
    }

    public void GorevleriKaydet(IEnumerable<Gorev> gorevler)
    {
        Kaydet(_gorevlerDosyaYolu, gorevler);
    }

    private static List<T> Oku<T>(string dosyaYolu)
    {
        if (!File.Exists(dosyaYolu))
        {
            return [];
        }

        var json = File.ReadAllText(dosyaYolu);
        return JsonSerializer.Deserialize<List<T>>(json, JsonOptions)
            ?? throw new InvalidDataException($"'{dosyaYolu}' dosyası geçerli bir liste içermiyor.");
    }

    private static void Kaydet<T>(string dosyaYolu, IEnumerable<T> veriler)
    {
        ArgumentNullException.ThrowIfNull(veriler);

        var klasorYolu = Path.GetDirectoryName(dosyaYolu);
        if (!string.IsNullOrEmpty(klasorYolu))
        {
            Directory.CreateDirectory(klasorYolu);
        }

        var json = JsonSerializer.Serialize(veriler, JsonOptions);
        File.WriteAllText(dosyaYolu, json);
    }
}
