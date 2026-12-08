using System.ComponentModel.DataAnnotations;

namespace TurnuvaOtomasyon.Models;

public class Oyuncu
{
    [Key]
    public int OyuncuId { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    [Display(Name = "Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [Display(Name = "Soyad")]
    public string Soyad { get; set; } = string.Empty;

    [Range(1, 99, ErrorMessage = "Forma numarası 1 ile 99 arasında olmalıdır.")]
    [Display(Name = "Forma No")]
    public int FormaNo { get; set; }

    [Required(ErrorMessage = "Mevki zorunludur.")]
    [Display(Name = "Mevki")]
    public string Mevki { get; set; } = string.Empty;

    [Range(15, 55, ErrorMessage = "Yaş 15 ile 55 arasında olmalıdır.")]
    [Display(Name = "Yaş")]
    public int Yas { get; set; }

    [Range(0, 500)]
    [Display(Name = "Gol Sayısı")]
    public int GolSayisi { get; set; }

    [Range(0, 500)]
    [Display(Name = "Asist Sayısı")]
    public int AsistSayisi { get; set; }

    [Display(Name = "Fotoğraf")]
    public string? ResimYolu { get; set; }

    [Required(ErrorMessage = "Takım seçimi zorunludur.")]
    [Display(Name = "Takım")]
    public int TakimId { get; set; }

    // 1: Kadroda, 0: Cezalı/Sakat, -1: Soft Deleted
    [Display(Name = "Durum")]
    public int Durum { get; set; } = 1;

    public Takim? Takim { get; set; }
    public ICollection<MacPerformans> MacPerformanslar { get; set; } = new List<MacPerformans>();
}
