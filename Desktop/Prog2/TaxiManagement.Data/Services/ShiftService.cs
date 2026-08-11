using Microsoft.EntityFrameworkCore;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Interfaces;
using TaxiManagement.Core.Models;

namespace TaxiManagement.Data.Services;

/// <summary>
/// Vardiya servis implementasyonu.
/// CRUD, LINQ tabanlı filtreleme ve raporlama operasyonları.
/// </summary>
public class ShiftService : IShiftService
{
    private readonly AppDbContext _context;

    public ShiftService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Shift>> GetAllAsync()
    {
        return await _context.Shifts
            .Include(s => s.Taxi)
            .Include(s => s.Driver)
            .OrderByDescending(s => s.ShiftDate)
            .ThenByDescending(s => s.StartTime)
            .ToListAsync();
    }

    /// <summary>
    /// LINQ ile filtreleme. Tarih, şoför ID ve araç ID'ye göre sorgu.
    /// </summary>
    public async Task<List<Shift>> FilterAsync(DateTime? date, int? driverId, int? taxiId)
    {
        var query = _context.Shifts
            .Include(s => s.Taxi)
            .Include(s => s.Driver)
            .AsQueryable();

        if (date.HasValue)
            query = query.Where(s => s.ShiftDate.Date == date.Value.Date);

        if (driverId.HasValue)
            query = query.Where(s => s.DriverId == driverId.Value);

        if (taxiId.HasValue)
            query = query.Where(s => s.TaxiId == taxiId.Value);

        return await query
            .OrderByDescending(s => s.ShiftDate)
            .ThenByDescending(s => s.StartTime)
            .ToListAsync();
    }

    public async Task<Shift?> GetByIdAsync(int id)
    {
        return await _context.Shifts
            .Include(s => s.Taxi)
            .Include(s => s.Driver)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    /// <summary>
    /// Yeni vardiya oluşturur. Audit alanları set edilir.
    /// </summary>
    public async Task<Shift> CreateAsync(ShiftDto dto, string currentUser)
    {
        var shift = new Shift
        {
            TaxiId = dto.TaxiId,
            DriverId = dto.DriverId,
            ShiftDate = dto.ShiftDate,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            TotalIncome = dto.TotalIncome,
            FuelExpense = dto.FuelExpense,
            Notes = dto.Notes,
            CreatedBy = currentUser,
            CreatedDate = DateTime.Now
        };

        _context.Shifts.Add(shift);
        await _context.SaveChangesAsync();

        // Navigation property'leri doldurmak için tekrar yükle
        await _context.Entry(shift).Reference(s => s.Taxi).LoadAsync();
        await _context.Entry(shift).Reference(s => s.Driver).LoadAsync();

        return shift;
    }

    /// <summary>
    /// Vardiya günceller. Audit alanları (ModifiedBy, ModifiedDate) set edilir.
    /// </summary>
    public async Task<Shift?> UpdateAsync(int id, ShiftDto dto, string currentUser)
    {
        var shift = await _context.Shifts.FindAsync(id);
        if (shift == null) return null;

        shift.TaxiId = dto.TaxiId;
        shift.DriverId = dto.DriverId;
        shift.ShiftDate = dto.ShiftDate;
        shift.StartTime = dto.StartTime;
        shift.EndTime = dto.EndTime;
        shift.TotalIncome = dto.TotalIncome;
        shift.FuelExpense = dto.FuelExpense;
        shift.Notes = dto.Notes;
        shift.ModifiedBy = currentUser;
        shift.ModifiedDate = DateTime.Now;

        await _context.SaveChangesAsync();

        await _context.Entry(shift).Reference(s => s.Taxi).LoadAsync();
        await _context.Entry(shift).Reference(s => s.Driver).LoadAsync();

        return shift;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var shift = await _context.Shifts.FindAsync(id);
        if (shift == null) return false;

        _context.Shifts.Remove(shift);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Şoför kendi vardiyasının kazanç ve yakıt bilgisini günceller.
    /// Sadece TotalIncome ve FuelExpense alanları değiştirilir.
    /// </summary>
    public async Task<bool> UpdateReportAsync(int id, decimal totalIncome, decimal fuelExpense, string currentUser)
    {
        var shift = await _context.Shifts.FindAsync(id);
        if (shift == null) return false;

        shift.TotalIncome = totalIncome;
        shift.FuelExpense = fuelExpense;
        shift.ModifiedBy = currentUser;
        shift.ModifiedDate = DateTime.Now;

        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Günlük özet raporu. Belirli bir günün toplam kazanç, gider ve net gelirini LINQ ile hesaplar.
    /// </summary>
    public async Task<object> GetDailySummaryAsync(DateTime date)
    {
        var shifts = await _context.Shifts
            .Where(s => s.ShiftDate.Date == date.Date)
            .Include(s => s.Driver)
            .Include(s => s.Taxi)
            .ToListAsync();

        // LINQ ile gruplama ve hesaplama
        var summary = new
        {
            Date = date.Date,
            TotalShifts = shifts.Count,
            TotalIncome = shifts.Sum(s => s.TotalIncome),
            TotalFuelExpense = shifts.Sum(s => s.FuelExpense),
            NetIncome = shifts.Sum(s => s.TotalIncome - s.FuelExpense),
            DriverCount = shifts.Select(s => s.DriverId).Distinct().Count(),
            TaxiCount = shifts.Select(s => s.TaxiId).Distinct().Count(),
            Details = shifts.Select(s => new
            {
                s.Id,
                DriverName = $"{s.Driver.FirstName} {s.Driver.LastName}",
                TaxiPlate = s.Taxi.PlateNumber,
                s.StartTime,
                s.EndTime,
                s.TotalIncome,
                s.FuelExpense,
                NetIncome = s.TotalIncome - s.FuelExpense
            }).ToList()
        };

        return summary;
    }

    /// <summary>
    /// Şoför bazında dönemsel özet raporu. Belirtilen tarih aralığındaki kazanç/gider bilgilerini LINQ ile hesaplar.
    /// </summary>
    public async Task<object> GetDriverSummaryAsync(int driverId, DateTime startDate, DateTime endDate)
    {
        var driver = await _context.Drivers.FindAsync(driverId);
        if (driver == null) return new { Error = "Şoför bulunamadı." };

        var shifts = await _context.Shifts
            .Where(s => s.DriverId == driverId && s.ShiftDate.Date >= startDate.Date && s.ShiftDate.Date <= endDate.Date)
            .Include(s => s.Taxi)
            .OrderBy(s => s.ShiftDate)
            .ToListAsync();

        // LINQ ile gruplama ve detaylı hesaplama
        var summary = new
        {
            DriverId = driverId,
            DriverName = $"{driver.FirstName} {driver.LastName}",
            Period = new { StartDate = startDate.Date, EndDate = endDate.Date },
            TotalShifts = shifts.Count,
            TotalIncome = shifts.Sum(s => s.TotalIncome),
            TotalFuelExpense = shifts.Sum(s => s.FuelExpense),
            NetIncome = shifts.Sum(s => s.TotalIncome - s.FuelExpense),
            AverageDailyIncome = shifts.Count > 0 ? shifts.Average(s => s.TotalIncome) : 0,
            DailyBreakdown = shifts
                .GroupBy(s => s.ShiftDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    ShiftCount = g.Count(),
                    DailyIncome = g.Sum(s => s.TotalIncome),
                    DailyExpense = g.Sum(s => s.FuelExpense),
                    DailyNet = g.Sum(s => s.TotalIncome - s.FuelExpense)
                })
                .OrderBy(x => x.Date)
                .ToList()
        };

        return summary;
    }

    /// <summary>
    /// Belirtilen yıl ve aya ait özet raporu hesaplar.
    /// </summary>
    public async Task<object> GetMonthlySummaryAsync(int year, int month)
    {
        var shifts = await _context.Shifts
            .Where(s => s.ShiftDate.Year == year && s.ShiftDate.Month == month)
            .ToListAsync();

        var summary = new
        {
            Year = year,
            Month = month,
            TotalShifts = shifts.Count,
            TotalIncome = shifts.Sum(s => s.TotalIncome),
            TotalFuelExpense = shifts.Sum(s => s.FuelExpense),
            NetIncome = shifts.Sum(s => s.TotalIncome - s.FuelExpense)
        };

        return summary;
    }
}
