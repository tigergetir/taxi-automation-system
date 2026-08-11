using TaxiManagement.Core.Interfaces;

namespace TaxiManagement.Api.Endpoints;

/// <summary>
/// Raporlama endpoint'leri. LINQ tabanlı sorgu sonuçları döner.
/// </summary>
public static class ReportEndpoints
{
    public static void MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports").WithTags("Reports").RequireAuthorization();

        // GET /api/reports/daily-summary?date=2024-01-15
        group.MapGet("/daily-summary", async (DateTime date, IShiftService shiftService) =>
        {
            var summary = await shiftService.GetDailySummaryAsync(date);
            return Results.Ok(summary);
        })
        .WithName("GetDailySummary");

        // GET /api/reports/monthly-summary?year=2024&month=1
        group.MapGet("/monthly-summary", async (int year, int month, IShiftService shiftService) =>
        {
            var summary = await shiftService.GetMonthlySummaryAsync(year, month);
            return Results.Ok(summary);
        })
        .WithName("GetMonthlySummary");

        // GET /api/reports/driver-summary/{driverId}?startDate=&endDate=
        group.MapGet("/driver-summary/{driverId:int}", async (int driverId, DateTime startDate, DateTime endDate, IShiftService shiftService) =>
        {
            if (startDate > endDate)
                return Results.BadRequest(new { Message = "Başlangıç tarihi bitiş tarihinden sonra olamaz." });

            var summary = await shiftService.GetDriverSummaryAsync(driverId, startDate, endDate);
            return Results.Ok(summary);
        })
        .WithName("GetDriverSummary");
    }
}
