using System.ComponentModel.DataAnnotations;

namespace TaxiManagement.Core.Models;

/// <summary>
/// Kullanıcı modeli. Login, Logout ve Şifre Değiştirme işlemleri için kullanılır.
/// BaseEntity'den miras alarak audit property'leri otomatik taşır.
/// </summary>
public class User : BaseEntity
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [MaxLength(50, ErrorMessage = "Kullanıcı adı en fazla 50 karakter olabilir.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [MaxLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir.")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = "Operator";

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Şoför rolündeki kullanıcılar için bağlı Driver kaydının ID'si.
    /// Admin/Operator için null kalır.
    /// </summary>
    public int? DriverId { get; set; }
}

