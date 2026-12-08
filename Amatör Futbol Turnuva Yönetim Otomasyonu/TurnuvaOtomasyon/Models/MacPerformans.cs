using System.ComponentModel.DataAnnotations;

namespace TurnuvaOtomasyon.Models;

public class MacPerformans
{
    [Key]
    public int MacPerformansId { get; set; }

    [Required]
    [Display(Name = "Maç")]
    public int MacId { get; set; }

    [Required]
    [Display(Name = "Oyuncu")]
    public int OyuncuId { get; set; }

    [Range(0, 20, ErrorMessage = "Gol sayısı 0 veya daha büyük olmalıdır.")]
    [Display(Name = "Gol")]
    public int Gol { get; set; } = 0;

    [Range(0, 20, ErrorMessage = "Asist sayısı 0 veya daha büyük olmalıdır.")]
    [Display(Name = "Asist")]
    public int Asist { get; set; } = 0;

    [Range(1.0, 10.0, ErrorMessage = "Reyting 1.0 ile 10.0 arasında olmalıdır.")]
    [Display(Name = "Reyting")]
    public double Reyting { get; set; } = 6.5;

    [Range(0, 2, ErrorMessage = "Bir maçta en fazla 2 sarı kart girilebilir.")]
    [Display(Name = "Sarı Kart")]
    public int SariKart { get; set; } = 0;

    [Range(0, 1, ErrorMessage = "Kırmızı kart 0 veya 1 olmalıdır.")]
    [Display(Name = "Kırmızı Kart")]
    public int KirmiziKart { get; set; } = 0;

    public int Durum { get; set; } = 1;

    public Mac? Mac { get; set; }
    public Oyuncu? Oyuncu { get; set; }
}
