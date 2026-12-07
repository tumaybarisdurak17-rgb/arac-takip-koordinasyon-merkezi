namespace AracTakipMerkezi.Models;

public class Arac
{
    public string Plaka { get; set; } = string.Empty;
    public string Marka { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public AracDurumu Durum { get; set; } = AracDurumu.Musait;
}
