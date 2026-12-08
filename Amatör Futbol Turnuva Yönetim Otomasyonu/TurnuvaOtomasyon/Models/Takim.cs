using System.ComponentModel.DataAnnotations;

namespace TurnuvaOtomasyon.Models;

public class Takim
{
    [Key]
    public int TakimId { get; set; }

    [Required(ErrorMessage = "Takım adı zorunludur.")]
    [Display(Name = "Takım Adı")]
    public string TakimAdi { get; set; } = string.Empty;

    [Display(Name = "Forma Rengi")]
    public string FormaRengi { get; set; } = string.Empty;

    [Display(Name = "Logo")]
    public string? LogoYolu { get; set; }

    [Required(ErrorMessage = "Turnuva seçimi zorunludur.")]
    [Display(Name = "Turnuva")]
    public int TurnuvaId { get; set; }

    public int Durum { get; set; } = 1;

    public Turnuva? Turnuva { get; set; }
    public ICollection<Oyuncu> Oyuncular { get; set; } = new List<Oyuncu>();
}
