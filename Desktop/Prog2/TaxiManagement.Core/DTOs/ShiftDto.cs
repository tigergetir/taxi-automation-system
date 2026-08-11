using System.ComponentModel.DataAnnotations;

namespace TaxiManagement.Core.DTOs;

public class ShiftDto
{
    [Required(ErrorMessage = "Araç seçimi zorunludur.")]
    public int TaxiId { get; set; }

    [Required(ErrorMessage = "Şoför seçimi zorunludur.")]
    public int DriverId { get; set; }

    [Required(ErrorMessage = "Vardiya tarihi zorunludur.")]
    public DateTime ShiftDate { get; set; }

    [Required(ErrorMessage = "Başlangıç saati zorunludur.")]
    public TimeSpan StartTime { get; set; }

    public TimeSpan? EndTime { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Toplam kazanç negatif olamaz.")]
    public decimal TotalIncome { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Yakıt gideri negatif olamaz.")]
    public decimal FuelExpense { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}
