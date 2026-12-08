namespace TurnuvaOtomasyon.Models;

public class PuanDurumuItem
{
    public int TakimId { get; set; }
    public string TakimAdi { get; set; } = string.Empty;
    public string? LogoYolu { get; set; }
    public string FormaRengi { get; set; } = string.Empty;
    public int Oynanan { get; set; }
    public int Galibiyet { get; set; }
    public int Beraberlik { get; set; }
    public int Maglubiyet { get; set; }
    public int AtilanGol { get; set; }
    public int YenilenGol { get; set; }
    public int Averaj => AtilanGol - YenilenGol;
    public int Puan => (Galibiyet * 3) + Beraberlik;
    public List<string> SonBesMac { get; set; } = new List<string>();
}
