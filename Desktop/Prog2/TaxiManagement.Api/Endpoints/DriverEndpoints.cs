using System.Security.Claims;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Interfaces;

namespace TaxiManagement.Api.Endpoints;

/// <summary>
/// Şoför yönetimi CRUD ve filtreleme endpoint'leri.
/// </summary>
public static class DriverEndpoints
{
    public static void MapDriverEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/drivers").WithTags("Drivers").RequireAuthorization();

        // GET /api/drivers?name=&licenseNumber=&isActive=
        group.MapGet("/", async (string? name, string? licenseNumber, bool? isActive, IDriverService driverService) =>
        {
            List<Core.Models.Driver> drivers;

            if (!string.IsNullOrWhiteSpace(name) || !string.IsNullOrWhiteSpace(licenseNumber) || isActive.HasValue)
                drivers = await driverService.FilterAsync(name, licenseNumber, isActive);
            else
                drivers = await driverService.GetAllAsync();

            return Results.Ok(drivers.Select(d => new
            {
                d.Id,
                d.FirstName,
                d.LastName,
                FullName = $"{d.FirstName} {d.LastName}",
                d.PhoneNumber,
                d.LicenseNumber,
                d.HireDate,
                d.IsActive,
                d.CreatedBy,
                d.CreatedDate,
                d.ModifiedBy,
                d.ModifiedDate
            }));
        })
        .WithName("GetAllDrivers");

        // GET /api/drivers/{id}
        group.MapGet("/{id:int}", async (int id, IDriverService driverService) =>
        {
            var driver = await driverService.GetByIdAsync(id);
            if (driver == null) return Results.NotFound(new { Message = "Şoför bulunamadı." });

            return Results.Ok(new
            {
                driver.Id,
                driver.FirstName,
                driver.LastName,
                FullName = $"{driver.FirstName} {driver.LastName}",
                driver.PhoneNumber,
                driver.LicenseNumber,
                driver.HireDate,
                driver.IsActive,
                driver.CreatedBy,
                driver.CreatedDate,
                driver.ModifiedBy,
                driver.ModifiedDate,
                ShiftCount = driver.Shifts?.Count ?? 0
            });
        })
        .WithName("GetDriverById");

        // POST /api/drivers
        group.MapPost("/", async (DriverDto dto, IDriverService driverService, HttpContext httpContext) =>
        {
            var currentUser = httpContext.User.FindFirst(ClaimTypes.Name)?.Value ?? "System";

            if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
                return Results.BadRequest(new { Message = "Ad ve soyad zorunludur." });

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber) || string.IsNullOrWhiteSpace(dto.LicenseNumber))
                return Results.BadRequest(new { Message = "Telefon ve ehliyet numarası zorunludur." });

            try
            {
                var driver = await driverService.CreateAsync(dto, currentUser);
                return Results.Created($"/api/drivers/{driver.Id}", new { driver.Id, driver.FirstName, driver.LastName });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { Message = $"Şoför oluşturulamadı: {ex.Message}" });
            }
        })
        .WithName("CreateDriver");

        // PUT /api/drivers/{id}
        group.MapPut("/{id:int}", async (int id, DriverDto dto, IDriverService driverService, HttpContext httpContext) =>
        {
            var currentUser = httpContext.User.FindFirst(ClaimTypes.Name)?.Value ?? "System";

            if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
                return Results.BadRequest(new { Message = "Ad ve soyad zorunludur." });

            var driver = await driverService.UpdateAsync(id, dto, currentUser);
            if (driver == null) return Results.NotFound(new { Message = "Şoför bulunamadı." });

            return Results.Ok(new { driver.Id, driver.FirstName, driver.LastName, driver.IsActive });
        })
        .WithName("UpdateDriver");

        // DELETE /api/drivers/{id}
        group.MapDelete("/{id:int}", async (int id, IDriverService driverService) =>
        {
            var result = await driverService.DeleteAsync(id);
            if (!result) return Results.NotFound(new { Message = "Şoför bulunamadı." });

            return Results.Ok(new { Message = "Şoför başarıyla silindi." });
        })
        .WithName("DeleteDriver");
    }
}
