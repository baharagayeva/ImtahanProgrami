using System.ComponentModel.DataAnnotations;

namespace ImtahanProgrami.Models;

public class Ders
{
    [Key]
    [StringLength(3)]
    public string DersKodu { get; set; } = null!;

    [Required]
    [StringLength(30)]
    public string DersAdi { get; set; } = null!;

    [Required]
    [Range(1, 11)]
    public int Sinif { get; set; }

    [Required]
    [StringLength(20)]
    public string MuellimAdi { get; set; } = null!;

    [Required]
    [StringLength(20)]
    public string MuellimSoyadi { get; set; } = null!;

    public ICollection<Imtahan> Imtahanlar { get; set; } = new List<Imtahan>();
}