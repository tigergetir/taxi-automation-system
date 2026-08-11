using System.Security.Claims;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Interfaces;

namespace TaxiManagement.Api.Endpoints;

/// <summary>
/// Taksi (araç) yönetimi CRUD ve filtreleme endpoint'leri.
/// </summary>
public static class TaxiEndpoints
{
    public static void MapTaxiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/taxis").WithTags("Taxis").RequireAuthorization();

        // GET /api/taxis?plateNumber=&brand=&isActive=
        group.MapGet("/", async (string? plateNumber, string? brand, bool? isActive, ITaxiService taxiService) =>
        {
            List<Core.Models.Taxi> taxis;

            if (!string.IsNullOrWhiteSpace(plateNumber) || !string.IsNullOrWhiteSpace(brand) || isActive.HasValue)
                taxis = await taxiService.FilterAsync(plateNumber, brand, isActive);
            else
                taxis = await taxiService.GetAllAsync();

            return Results.Ok(taxis.Select(t => new
            {
                t.Id,
                t.PlateNumber,
                t.Brand,
                t.Model,
                t.Year,
                t.Color,
                t.IsActive,
                t.CurrentLatitude,
                t.CurrentLongitude,
                t.CreatedBy,
                t.CreatedDate,
                t.ModifiedBy,
                t.ModifiedDate,
                t.DriverId,
                DriverName = t.Driver != null ? $"{t.Driver.FirstName} {t.Driver.LastName}" : null
            }));
        })
        .WithName("GetAllTaxis");

        // GET /api/taxis/{id}
        group.MapGet("/{id:int}", async (int id, ITaxiService taxiService) =>
        {
            var taxi = await taxiService.GetByIdAsync(id);
            if (taxi == null) return Results.NotFound(new { Message = "Araç bulunamadı." });

            return Results.Ok(new
            {
                taxi.Id,
                taxi.PlateNumber,
                taxi.Brand,
                taxi.Model,
                taxi.Year,
                taxi.Color,
                taxi.IsActive,
                taxi.CurrentLatitude,
                taxi.CurrentLongitude,
                taxi.CreatedBy,
                taxi.CreatedDate,
                taxi.ModifiedBy,
                taxi.ModifiedDate,
                taxi.DriverId,
                DriverName = taxi.Driver != null ? $"{taxi.Driver.FirstName} {taxi.Driver.LastName}" : null,
                ShiftCount = taxi.Shifts?.Count ?? 0
            });
        })
        .WithName("GetTaxiById");

        // POST /api/taxis
        group.MapPost("/", async (TaxiDto dto, ITaxiService taxiService, HttpContext httpContext) =>
        {
            var currentUser = httpContext.User.FindFirst(ClaimTypes.Name)?.Value ?? "System";

            if (string.IsNullOrWhiteSpace(dto.PlateNumber) || string.IsNullOrWhiteSpace(dto.Brand) || string.IsNullOrWhiteSpace(dto.Model))
                return Results.BadRequest(new { Message = "Plaka, marka ve model zorunludur." });

            try
            {
                var taxi = await taxiService.CreateAsync(dto, currentUser);
                return Results.Created($"/api/taxis/{taxi.Id}", new { taxi.Id, taxi.PlateNumber, taxi.Brand, taxi.Model, taxi.DriverId });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { Message = $"Araç oluşturulamadı: {ex.Message}" });
            }
        })
        .WithName("CreateTaxi");

        // PUT /api/taxis/{id}
        group.MapPut("/{id:int}", async (int id, TaxiDto dto, ITaxiService taxiService, HttpContext httpContext) =>
        {
            var currentUser = httpContext.User.FindFirst(ClaimTypes.Name)?.Value ?? "System";

            if (string.IsNullOrWhiteSpace(dto.PlateNumber) || string.IsNullOrWhiteSpace(dto.Brand) || string.IsNullOrWhiteSpace(dto.Model))
                return Results.BadRequest(new { Message = "Plaka, marka ve model zorunludur." });

            var taxi = await taxiService.UpdateAsync(id, dto, currentUser);
            if (taxi == null) return Results.NotFound(new { Message = "Araç bulunamadı." });

            return Results.Ok(new { taxi.Id, taxi.PlateNumber, taxi.Brand, taxi.Model, taxi.IsActive, taxi.DriverId });
        })
        .WithName("UpdateTaxi");

        // DELETE /api/taxis/{id}
        group.MapDelete("/{id:int}", async (int id, ITaxiService taxiService) =>
        {
            var result = await taxiService.DeleteAsync(id);
            if (!result) return Results.NotFound(new { Message = "Araç bulunamadı." });

            return Results.Ok(new { Message = "Araç başarıyla silindi." });
        })
        .WithName("DeleteTaxi");
    }
}
