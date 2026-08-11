using System.ComponentModel.DataAnnotations;

namespace TaxiManagement.Core.Models;

/// <summary>
/// Tüm entity'lerin miras aldığı temel sınıf.
/// Audit property'leri (kim, ne zaman ekledi/güncelledi) içerir.
/// OOP - Inheritance prensibi uygulanır.
/// </summary>
public abstract class BaseEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string CreatedBy { get; set; } = string.Empty;

    [Required]
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    [MaxLength(50)]
    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
