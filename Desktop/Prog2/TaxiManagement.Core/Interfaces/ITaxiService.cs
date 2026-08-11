using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Models;

namespace TaxiManagement.Core.Interfaces;

/// <summary>
/// Taksi (araç) işlemleri için servis arayüzü.
/// CRUD ve filtreleme operasyonları.
/// </summary>
public interface ITaxiService
{
    Task<List<Taxi>> GetAllAsync();
    Task<List<Taxi>> FilterAsync(string? plateNumber, string? brand, bool? isActive);
    Task<Taxi?> GetByIdAsync(int id);
    Task<Taxi> CreateAsync(TaxiDto dto, string currentUser);
    Task<Taxi?> UpdateAsync(int id, TaxiDto dto, string currentUser);
    Task<bool> DeleteAsync(int id);
}
