using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Models;

namespace TaxiManagement.Core.Interfaces;

/// <summary>
/// Şoför işlemleri için servis arayüzü.
/// CRUD ve filtreleme operasyonları.
/// </summary>
public interface IDriverService
{
    Task<List<Driver>> GetAllAsync();
    Task<List<Driver>> FilterAsync(string? name, string? licenseNumber, bool? isActive);
    Task<Driver?> GetByIdAsync(int id);
    Task<Driver> CreateAsync(DriverDto dto, string currentUser);
    Task<Driver?> UpdateAsync(int id, DriverDto dto, string currentUser);
    Task<bool> DeleteAsync(int id);
}
