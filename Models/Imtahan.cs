using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ImtahanProgrami.Models;

public class Imtahan
{
    public int Id { get; set; }

    [Required]
    [StringLength(3)]
    public string DersKodu { get; set; } = null!;

    [ForeignKey(nameof(DersKodu))]
    public Ders? Ders { get; set; }

    [Required]
    public int SagirdNomresi { get; set; }

    [ForeignKey(nameof(SagirdNomresi))]
    public Sagird? Sagird { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime ImtahanTarixi { get; set; }

    [Required]
    [Range(0, 9)]
    public int Qiymet { get; set; }
}