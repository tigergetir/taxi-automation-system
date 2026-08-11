using Microsoft.EntityFrameworkCore;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Interfaces;
using TaxiManagement.Core.Models;

namespace TaxiManagement.Data.Services;

/// <summary>
/// Taksi (araç) servis implementasyonu.
/// CRUD ve LINQ tabanlı filtreleme operasyonları.
/// </summary>
public class TaxiService : ITaxiService
{
    private readonly AppDbContext _context;

    public TaxiService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Taxi>> GetAllAsync()
    {
        return await _context.Taxis
            .Include(t => t.Driver)
            .OrderBy(t => t.PlateNumber)
            .ToListAsync();
    }

    /// <summary>
    /// LINQ ile filtreleme. Plaka, marka ve aktiflik durumuna göre sorgu.
    /// </summary>
    public async Task<List<Taxi>> FilterAsync(string? plateNumber, string? brand, bool? isActive)
    {
        var query = _context.Taxis.AsQueryable();

        if (!string.IsNullOrWhiteSpace(plateNumber))
            query = query.Where(t => t.PlateNumber.Contains(plateNumber));

        if (!string.IsNullOrWhiteSpace(brand))
            query = query.Where(t => t.Brand.Contains(brand));

        if (isActive.HasValue)
            query = query.Where(t => t.IsActive == isActive.Value);

        return await query.OrderBy(t => t.PlateNumber).ToListAsync();
    }

    public async Task<Taxi?> GetByIdAsync(int id)
    {
        return await _context.Taxis
            .Include(t => t.Shifts)
            .Include(t => t.Driver)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    /// <summary>
    /// Yeni araç oluşturur. Audit alanları set edilir.
    /// </summary>
    public async Task<Taxi> CreateAsync(TaxiDto dto, string currentUser)
    {
        var taxi = new Taxi
        {
            PlateNumber = dto.PlateNumber,
            Brand = dto.Brand,
            Model = dto.Model,
            Year = dto.Year,
            Color = dto.Color,
            IsActive = dto.IsActive,
            CurrentLatitude = dto.CurrentLatitude,
            CurrentLongitude = dto.CurrentLongitude,
            DriverId = dto.DriverId,
            CreatedBy = currentUser,
            CreatedDate = DateTime.Now
        };

        _context.Taxis.Add(taxi);
        await _context.SaveChangesAsync();
        return taxi;
    }

    /// <summary>
    /// Araç günceller. Audit alanları (ModifiedBy, ModifiedDate) set edilir.
    /// </summary>
    public async Task<Taxi?> UpdateAsync(int id, TaxiDto dto, string currentUser)
    {
        var taxi = await _context.Taxis.FindAsync(id);
        if (taxi == null) return null;

        taxi.PlateNumber = dto.PlateNumber;
        taxi.Brand = dto.Brand;
        taxi.Model = dto.Model;
        taxi.Year = dto.Year;
        taxi.Color = dto.Color;
        taxi.IsActive = dto.IsActive;
        taxi.CurrentLatitude = dto.CurrentLatitude;
        taxi.CurrentLongitude = dto.CurrentLongitude;
        taxi.DriverId = dto.DriverId;
        taxi.ModifiedBy = currentUser;
        taxi.ModifiedDate = DateTime.Now;

        await _context.SaveChangesAsync();
        return taxi;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var taxi = await _context.Taxis.Include(t => t.Shifts).FirstOrDefaultAsync(t => t.Id == id);
        if (taxi == null) return false;

        // Cascade delete related shifts to avoid FK constraint violation
        if (taxi.Shifts != null && taxi.Shifts.Any())
        {
            _context.Shifts.RemoveRange(taxi.Shifts);
        }

        _context.Taxis.Remove(taxi);
        await _context.SaveChangesAsync();
        return true;
    }
}
