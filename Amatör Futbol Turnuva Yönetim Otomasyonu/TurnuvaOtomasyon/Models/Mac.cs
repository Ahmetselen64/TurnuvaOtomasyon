using System.ComponentModel.DataAnnotations;

namespace TurnuvaOtomasyon.Models;

public class Mac
{
    [Key]
    public int MacId { get; set; }

    [Required(ErrorMessage = "Turnuva seçimi zorunludur.")]
    [Display(Name = "Turnuva")]
    public int TurnuvaId { get; set; }

    [Required(ErrorMessage = "Ev sahibi takım zorunludur.")]
    [Display(Name = "Ev Sahibi Takım")]
    public int EvSahibiTakimId { get; set; }

    [Required(ErrorMessage = "Deplasman takımı zorunludur.")]
    [Display(Name = "Deplasman Takımı")]
    public int DeplasmanTakimId { get; set; }

    [Display(Name = "Ev Sahibi Skor")]
    [Range(0, 99)]
    public int? EvSahibiSkor { get; set; }

    [Display(Name = "Deplasman Skor")]
    [Range(0, 99)]
    public int? DeplasmanSkor { get; set; }

    [Display(Name = "Maç Tarihi")]
    public DateTime MacTarihi { get; set; } = DateTime.Now;

    // 0: Oynanmadı, 1: Oynandı
    [Display(Name = "Oynandı Mı")]
    public int OynandiMi { get; set; } = 0;

    public int Durum { get; set; } = 1;

    public Turnuva? Turnuva { get; set; }
    public Takim? EvSahibiTakim { get; set; }
    public Takim? DeplasmanTakim { get; set; }
    public ICollection<MacPerformans> Performanslar { get; set; } = new List<MacPerformans>();
}
