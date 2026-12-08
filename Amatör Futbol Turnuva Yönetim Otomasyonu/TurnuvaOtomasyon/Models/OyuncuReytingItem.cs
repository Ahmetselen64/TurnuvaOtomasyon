namespace TurnuvaOtomasyon.Models;

public class OyuncuReytingItem
{
    public Oyuncu Oyuncu { get; set; } = null!;
    public double OrtalamaReyting { get; set; }
    public int MacSayisi { get; set; }
}
