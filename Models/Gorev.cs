namespace AracTakipMerkezi.Models;

public class Gorev
{
    public int Id { get; set; }
    public string Plaka { get; set; } = string.Empty;
    public string Surucu { get; set; } = string.Empty;
    public string GorevYeri { get; set; } = string.Empty;
    public DateTime BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
}
