using System.ComponentModel.DataAnnotations;

namespace TaxiManagement.Core.DTOs;

public class UserDto
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [MaxLength(50, ErrorMessage = "Kullanıcı adı en fazla 50 karakter olabilir.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [MaxLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    public string Password { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Role { get; set; } = "Operator";

    public bool IsActive { get; set; } = true;

    /// <summary>Şoför rolü için bağlı Driver ID'si (opsiyonel).</summary>
    public int? DriverId { get; set; }
}

public class UserUpdateDto
{
    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [MaxLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir.")]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Role { get; set; } = "Operator";

    public bool IsActive { get; set; } = true;

    /// <summary>Şoför rolü için bağlı Driver ID'si (opsiyonel).</summary>
    public int? DriverId { get; set; }
}
