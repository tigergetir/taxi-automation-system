using System.ComponentModel.DataAnnotations;

namespace TaxiManagement.Core.DTOs;

public class DriverDto
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [MaxLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [MaxLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon numarası zorunludur.")]
    [MaxLength(15, ErrorMessage = "Telefon en fazla 15 karakter olabilir.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ehliyet numarası zorunludur.")]
    [MaxLength(20, ErrorMessage = "Ehliyet numarası en fazla 20 karakter olabilir.")]
    public string LicenseNumber { get; set; } = string.Empty;

    public DateTime HireDate { get; set; } = DateTime.Now;

    public bool IsActive { get; set; } = true;
}
