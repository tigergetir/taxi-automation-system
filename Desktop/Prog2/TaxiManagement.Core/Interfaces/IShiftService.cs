using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Models;

namespace TaxiManagement.Core.Interfaces;

/// <summary>
/// Vardiya işlemleri için servis arayüzü.
/// CRUD, filtreleme ve raporlama operasyonları.
/// </summary>
public interface IShiftService
{
    Task<List<Shift>> GetAllAsync();
    Task<List<Shift>> FilterAsync(DateTime? date, int? driverId, int? taxiId);
    Task<Shift?> GetByIdAsync(int id);
    Task<Shift> CreateAsync(ShiftDto dto, string currentUser);
    Task<Shift?> UpdateAsync(int id, ShiftDto dto, string currentUser);
    Task<bool> DeleteAsync(int id);
    Task<bool> UpdateReportAsync(int id, decimal totalIncome, decimal fuelExpense, string currentUser);

    // Raporlama metotları — LINQ ile sorgu
    Task<object> GetDailySummaryAsync(DateTime date);
    Task<object> GetMonthlySummaryAsync(int year, int month);
    Task<object> GetDriverSummaryAsync(int driverId, DateTime startDate, DateTime endDate);
}
