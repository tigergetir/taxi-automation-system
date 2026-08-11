using System.Security.Claims;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Interfaces;

namespace TaxiManagement.Api.Endpoints;

/// <summary>
/// Vardiya yönetimi CRUD ve filtreleme endpoint'leri.
/// </summary>
public static class ShiftEndpoints
{
    public static void MapShiftEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/shifts").WithTags("Shifts").RequireAuthorization();

        // GET /api/shifts?date=&driverId=&taxiId=
        group.MapGet("/", async (DateTime? date, int? driverId, int? taxiId, IShiftService shiftService) =>
        {
            List<Core.Models.Shift> shifts;

            if (date.HasValue || driverId.HasValue || taxiId.HasValue)
                shifts = await shiftService.FilterAsync(date, driverId, taxiId);
            else
                shifts = await shiftService.GetAllAsync();

            return Results.Ok(shifts.Select(s => new
            {
                s.Id,
                s.TaxiId,
                TaxiPlate = s.Taxi?.PlateNumber,
                s.DriverId,
                DriverName = s.Driver != null ? $"{s.Driver.FirstName} {s.Driver.LastName}" : null,
                s.ShiftDate,
                s.StartTime,
                s.EndTime,
                s.TotalIncome,
                s.FuelExpense,
                NetIncome = s.TotalIncome - s.FuelExpense,
                s.Notes,
                s.CreatedBy,
                s.CreatedDate,
                s.ModifiedBy,
                s.ModifiedDate
            }));
        })
        .WithName("GetAllShifts");

        // GET /api/shifts/{id}
        group.MapGet("/{id:int}", async (int id, IShiftService shiftService) =>
        {
            var shift = await shiftService.GetByIdAsync(id);
            if (shift == null) return Results.NotFound(new { Message = "Vardiya bulunamadı." });

            return Results.Ok(new
            {
                shift.Id,
                shift.TaxiId,
                TaxiPlate = shift.Taxi?.PlateNumber,
                TaxiBrand = shift.Taxi?.Brand,
                shift.DriverId,
                DriverName = shift.Driver != null ? $"{shift.Driver.FirstName} {shift.Driver.LastName}" : null,
                shift.ShiftDate,
                shift.StartTime,
                shift.EndTime,
                shift.TotalIncome,
                shift.FuelExpense,
                NetIncome = shift.TotalIncome - shift.FuelExpense,
                shift.Notes,
                shift.CreatedBy,
                shift.CreatedDate,
                shift.ModifiedBy,
                shift.ModifiedDate
            });
        })
        .WithName("GetShiftById");

        // POST /api/shifts
        group.MapPost("/", async (ShiftDto dto, IShiftService shiftService, HttpContext httpContext) =>
        {
            var currentUser = httpContext.User.FindFirst(ClaimTypes.Name)?.Value ?? "System";

            if (dto.TaxiId <= 0 || dto.DriverId <= 0)
                return Results.BadRequest(new { Message = "Araç ve şoför seçimi zorunludur." });

            try
            {
                var shift = await shiftService.CreateAsync(dto, currentUser);
                return Results.Created($"/api/shifts/{shift.Id}", new
                {
                    shift.Id,
                    shift.TaxiId,
                    shift.DriverId,
                    shift.ShiftDate,
                    shift.TotalIncome
                });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { Message = $"Vardiya oluşturulamadı: {ex.Message}" });
            }
        })
        .WithName("CreateShift");

        // PUT /api/shifts/{id}
        group.MapPut("/{id:int}", async (int id, ShiftDto dto, IShiftService shiftService, HttpContext httpContext) =>
        {
            var currentUser = httpContext.User.FindFirst(ClaimTypes.Name)?.Value ?? "System";

            if (dto.TaxiId <= 0 || dto.DriverId <= 0)
                return Results.BadRequest(new { Message = "Araç ve şoför seçimi zorunludur." });

            var shift = await shiftService.UpdateAsync(id, dto, currentUser);
            if (shift == null) return Results.NotFound(new { Message = "Vardiya bulunamadı." });

            return Results.Ok(new { shift.Id, shift.TaxiId, shift.DriverId, shift.ShiftDate, shift.TotalIncome });
        })
        .WithName("UpdateShift");

        // DELETE /api/shifts/{id}
        group.MapDelete("/{id:int}", async (int id, IShiftService shiftService) =>
        {
            var result = await shiftService.DeleteAsync(id);
            if (!result) return Results.NotFound(new { Message = "Vardiya bulunamadı." });

            return Results.Ok(new { Message = "Vardiya başarıyla silindi." });
        })
        .WithName("DeleteShift");

        // PATCH /api/shifts/{id}/report — Şoför kazanç/yakıt girişi
        group.MapPatch("/{id:int}/report", async (int id, ReportUpdateRequest req, IShiftService shiftService, HttpContext httpContext) =>
        {
            var currentUser = httpContext.User.FindFirst(ClaimTypes.Name)?.Value ?? "System";

            if (req.TotalIncome < 0 || req.FuelExpense < 0)
                return Results.BadRequest(new { Message = "Kazanç ve yakıt gideri negatif olamaz." });

            var result = await shiftService.UpdateReportAsync(id, req.TotalIncome, req.FuelExpense, currentUser);
            if (!result) return Results.NotFound(new { Message = "Vardiya bulunamadı." });

            return Results.Ok(new { Message = "Vardiya raporu güncellendi.", ShiftId = id, req.TotalIncome, req.FuelExpense });
        })
        .WithName("UpdateShiftReport");
    }
}

/// <summary>
/// Şoför kazanç/yakıt güncelleme isteği.
/// </summary>
public record ReportUpdateRequest(decimal TotalIncome, decimal FuelExpense);
