using System.ComponentModel.DataAnnotations;

namespace TurnuvaOtomasyon.Models;

public class Turnuva
{
    [Key]
    public int TurnuvaId { get; set; }

    [Required(ErrorMessage = "Turnuva adı zorunludur.")]
    [Display(Name = "Turnuva Adı")]
    public string TurnuvaAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sezon zorunludur.")]
    [Display(Name = "Sezon")]
    public string Sezon { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime BaslangicTarihi { get; set; } = DateTime.Today;

    public int Durum { get; set; } = 1;

    public ICollection<Takim> Takimlar { get; set; } = new List<Takim>();
    public ICollection<Mac> Maclar { get; set; } = new List<Mac>();
}
