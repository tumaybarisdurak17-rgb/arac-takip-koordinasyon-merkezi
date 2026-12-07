using AracTakipMerkezi.Models;

namespace AracTakipMerkezi.Services;

public class AracServisi
{
    private readonly VeriDeposu _veriDeposu;

    public AracServisi(VeriDeposu veriDeposu)
    {
        _veriDeposu = veriDeposu ?? throw new ArgumentNullException(nameof(veriDeposu));
    }

    public List<Arac> TumAraclariGetir()
    {
        return _veriDeposu.AraclariGetir();
    }

    public List<Gorev> TumGorevleriGetir()
    {
        return _veriDeposu.GorevleriGetir();
    }

    public bool PlakaKayitliMi(string plaka)
    {
        var normalizePlaka = PlakaNormallestir(plaka);
        return _veriDeposu.AraclariGetir()
            .Any(arac => PlakaNormallestir(arac.Plaka) == normalizePlaka);
    }

    public void AracEkle(Arac arac)
    {
        ArgumentNullException.ThrowIfNull(arac);

        var standartPlaka = PlakaStandartlastir(arac.Plaka);
        var araclar = _veriDeposu.AraclariGetir();
        if (araclar.Any(mevcut => PlakaNormallestir(mevcut.Plaka) == PlakaNormallestir(standartPlaka)))
        {
            throw new InvalidOperationException("Bu plakaya sahip bir araç zaten kayıtlı.");
        }

        arac.Plaka = standartPlaka;
        araclar.Add(arac);
        _veriDeposu.AraclariKaydet(araclar);
    }

    public Gorev GoreveAta(string plaka, string surucu, string gorevYeri)
    {
        var araclar = _veriDeposu.AraclariGetir();
        var arac = AraciBul(araclar, plaka);

        if (arac.Durum != AracDurumu.Musait)
        {
            throw new InvalidOperationException("Yalnızca müsait durumdaki araçlar göreve atanabilir.");
        }

        var gorevler = _veriDeposu.GorevleriGetir();
        var gorev = new Gorev
        {
            Id = checked(gorevler.Select(g => g.Id).DefaultIfEmpty(0).Max() + 1),
            Plaka = arac.Plaka,
            Surucu = surucu,
            GorevYeri = gorevYeri,
            BaslangicTarihi = DateTime.Now
        };

        arac.Durum = AracDurumu.Gorevde;
        gorevler.Add(gorev);
        _veriDeposu.GorevleriKaydet(gorevler);
        _veriDeposu.AraclariKaydet(araclar);

        return gorev;
    }

    public void GoreviTamamla(int gorevId)
    {
        var gorevler = _veriDeposu.GorevleriGetir();
        var gorev = gorevler.SingleOrDefault(g => g.Id == gorevId)
            ?? throw new InvalidOperationException("Belirtilen görev bulunamadı.");

        if (gorev.BitisTarihi.HasValue)
        {
            throw new InvalidOperationException("Bu görev zaten tamamlanmış.");
        }

        var araclar = _veriDeposu.AraclariGetir();
        var arac = AraciBul(araclar, gorev.Plaka);

        gorev.BitisTarihi = DateTime.Now;
        arac.Durum = AracDurumu.Musait;

        _veriDeposu.GorevleriKaydet(gorevler);
        _veriDeposu.AraclariKaydet(araclar);
    }

    public void BakimDurumunuDegistir(string plaka, bool bakimda)
    {
        var araclar = _veriDeposu.AraclariGetir();
        var arac = AraciBul(araclar, plaka);

        if (arac.Durum == AracDurumu.Gorevde)
        {
            throw new InvalidOperationException("Görevdeki aracın bakım durumu değiştirilemez.");
        }

        arac.Durum = bakimda ? AracDurumu.Bakimda : AracDurumu.Musait;
        _veriDeposu.AraclariKaydet(araclar);
    }

    private static Arac AraciBul(IEnumerable<Arac> araclar, string plaka)
    {
        var normalizePlaka = PlakaNormallestir(plaka);
        return araclar.FirstOrDefault(arac => PlakaNormallestir(arac.Plaka) == normalizePlaka)
            ?? throw new InvalidOperationException("Belirtilen plakaya sahip araç bulunamadı.");
    }

    private static string PlakaNormallestir(string plaka)
    {
        ArgumentNullException.ThrowIfNull(plaka);
        return string.Concat(plaka.Where(karakter => !char.IsWhiteSpace(karakter))).ToUpperInvariant();
    }

    private static string PlakaStandartlastir(string plaka)
    {
        ArgumentNullException.ThrowIfNull(plaka);
        return string.Join(" ", plaka.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            .ToUpperInvariant();
    }
}
