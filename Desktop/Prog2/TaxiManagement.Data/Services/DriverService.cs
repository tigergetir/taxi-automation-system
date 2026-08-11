using Microsoft.EntityFrameworkCore;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Interfaces;
using TaxiManagement.Core.Models;

namespace TaxiManagement.Data.Services;

/// <summary>
/// Şoför servis implementasyonu.
/// CRUD ve LINQ tabanlı filtreleme operasyonları.
/// </summary>
public class DriverService : IDriverService
{
    private readonly AppDbContext _context;

    public DriverService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Driver>> GetAllAsync()
    {
        return await _context.Drivers
            .OrderBy(d => d.FirstName)
            .ThenBy(d => d.LastName)
            .ToListAsync();
    }

    /// <summary>
    /// LINQ ile filtreleme. Ad/soyad, ehliyet numarası ve aktiflik durumuna göre sorgu.
    /// </summary>
    public async Task<List<Driver>> FilterAsync(string? name, string? licenseNumber, bool? isActive)
    {
        var query = _context.Drivers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(d => d.FirstName.Contains(name) || d.LastName.Contains(name));

        if (!string.IsNullOrWhiteSpace(licenseNumber))
            query = query.Where(d => d.LicenseNumber.Contains(licenseNumber));

        if (isActive.HasValue)
            query = query.Where(d => d.IsActive == isActive.Value);

        return await query
            .OrderBy(d => d.FirstName)
            .ThenBy(d => d.LastName)
            .ToListAsync();
    }

    public async Task<Driver?> GetByIdAsync(int id)
    {
        return await _context.Drivers
            .Include(d => d.Shifts)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    /// <summary>
    /// Yeni şoför oluşturur. Audit alanları set edilir.
    /// </summary>
    public async Task<Driver> CreateAsync(DriverDto dto, string currentUser)
    {
        var driver = new Driver
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber,
            LicenseNumber = dto.LicenseNumber,
            HireDate = dto.HireDate,
            IsActive = dto.IsActive,
            CreatedBy = currentUser,
            CreatedDate = DateTime.Now
        };

        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync();
        return driver;
    }

    /// <summary>
    /// Şoför günceller. Audit alanları (ModifiedBy, ModifiedDate) set edilir.
    /// </summary>
    public async Task<Driver?> UpdateAsync(int id, DriverDto dto, string currentUser)
    {
        var driver = await _context.Drivers.FindAsync(id);
        if (driver == null) return null;

        driver.FirstName = dto.FirstName;
        driver.LastName = dto.LastName;
        driver.PhoneNumber = dto.PhoneNumber;
        driver.LicenseNumber = dto.LicenseNumber;
        driver.HireDate = dto.HireDate;
        driver.IsActive = dto.IsActive;
        driver.ModifiedBy = currentUser;
        driver.ModifiedDate = DateTime.Now;

        await _context.SaveChangesAsync();
        return driver;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var driver = await _context.Drivers.Include(d => d.Shifts).FirstOrDefaultAsync(d => d.Id == id);
        if (driver == null) return false;

        // Cascade delete related shifts to avoid FK constraint violation
        if (driver.Shifts != null && driver.Shifts.Any())
        {
            _context.Shifts.RemoveRange(driver.Shifts);
        }

        // Unlink any Taxis and Users that are connected to this driver
        var taxis = await _context.Taxis.Where(t => t.DriverId == id).ToListAsync();
        foreach (var taxi in taxis)
        {
            taxi.DriverId = null;
        }

        var users = await _context.Users.Where(u => u.DriverId == id).ToListAsync();
        foreach (var user in users)
        {
            user.DriverId = null;
        }

        _context.Drivers.Remove(driver);
        await _context.SaveChangesAsync();
        return true;
    }
}
