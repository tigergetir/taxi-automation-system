using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaxiManagement.Core.Models;

/// <summary>
/// Vardiya modeli. Şoförün hangi araçla, hangi tarih/saatte çalıştığını ve kazancını tutar.
/// </summary>
public class Shift : BaseEntity
{
    [Required]
    public int TaxiId { get; set; }

    [Required]
    public int DriverId { get; set; }

    [Required]
    public DateTime ShiftDate { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    public TimeSpan? EndTime { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue, ErrorMessage = "Toplam kazanç negatif olamaz.")]
    public decimal TotalIncome { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue, ErrorMessage = "Yakıt gideri negatif olamaz.")]
    public decimal FuelExpense { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(TaxiId))]
    public virtual Taxi Taxi { get; set; } = null!;

    [ForeignKey(nameof(DriverId))]
    public virtual Driver Driver { get; set; } = null!;
}
