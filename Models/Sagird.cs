using System.ComponentModel.DataAnnotations;

namespace ImtahanProgrami.Models;

public class Sagird
{
    [Key]
    [Range(1, 99999)]
    public int Nomre { get; set; }

    [Required]
    [StringLength(30)]
    public string Ad { get; set; } = null!;

    [Required]
    [StringLength(30)]
    public string Soyad { get; set; } = null!;

    [Required]
    [Range(1, 11)]
    public int Sinif { get; set; }

    public ICollection<Imtahan> Imtahanlar { get; set; } = new List<Imtahan>();
}