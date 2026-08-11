using System.ComponentModel.DataAnnotations;

namespace TaxiManagement.Core.DTOs;

public class TaxiDto
{
    [Required(ErrorMessage = "Plaka numarası zorunludur.")]
    [MaxLength(15, ErrorMessage = "Plaka en fazla 15 karakter olabilir.")]
    public string PlateNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Marka zorunludur.")]
    [MaxLength(50, ErrorMessage = "Marka en fazla 50 karakter olabilir.")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model zorunludur.")]
    [MaxLength(50, ErrorMessage = "Model en fazla 50 karakter olabilir.")]
    public string Model { get; set; } = string.Empty;

    [Range(1990, 2100, ErrorMessage = "Geçerli bir model yılı giriniz.")]
    public int Year { get; set; }

    [MaxLength(30)]
    public string? Color { get; set; }

    public bool IsActive { get; set; } = true;

    public double? CurrentLatitude { get; set; }
    public double? CurrentLongitude { get; set; }
    
    public int? DriverId { get; set; }
}
