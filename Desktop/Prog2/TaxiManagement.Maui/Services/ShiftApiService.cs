using System.Net.Http.Json;
using System.Text.Json;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Models;
using TaxiManagement.Maui.Helpers;

namespace TaxiManagement.Maui.Services;

/// <summary>
/// Vardiya API servisi.
/// CRUD, filtreleme ve raporlama işlemlerini API'ye iletir.
/// </summary>
public class ShiftApiService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<List<Shift>> GetAllAsync(DateTime? date = null, int? driverId = null, int? taxiId = null)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();

            var queryParams = new List<string>();
            if (date.HasValue) queryParams.Add($"date={date.Value:yyyy-MM-dd}");
            if (driverId.HasValue) queryParams.Add($"driverId={driverId.Value}");
            if (taxiId.HasValue) queryParams.Add($"taxiId={taxiId.Value}");
            queryParams.Add($"_t={DateTime.UtcNow.Ticks}");

            var query = "?" + string.Join("&", queryParams);
            var response = await client.GetAsync($"/api/shifts{query}");

            if (response.IsSuccessStatusCode)
            {
                var shifts = await response.Content.ReadFromJsonAsync<List<Shift>>(JsonOptions);
                return shifts ?? new List<Shift>();
            }

            return new List<Shift>();
        }
        catch
        {
            return new List<Shift>();
        }
    }

    public async Task<Shift?> GetByIdAsync(int id)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.GetAsync($"/api/shifts/{id}");

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Shift>(JsonOptions);

            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<(bool Success, string Message)> CreateAsync(ShiftDto dto)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.PostAsJsonAsync("/api/shifts", dto);

            if (response.IsSuccessStatusCode)
                return (true, "Vardiya başarıyla eklendi.");

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Hata: {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı hatası: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> UpdateAsync(int id, ShiftDto dto)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.PutAsJsonAsync($"/api/shifts/{id}", dto);

            if (response.IsSuccessStatusCode)
                return (true, "Vardiya başarıyla güncellendi.");

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Hata: {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı hatası: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.DeleteAsync($"/api/shifts/{id}");

            if (response.IsSuccessStatusCode)
                return (true, "Vardiya başarıyla silindi.");

            return (false, "Vardiya silinemedi.");
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı hatası: {ex.Message}");
        }
    }

    /// <summary>
    /// Giriş yapmış şoförün bugünkü vardiyasını getirir.
    /// </summary>
    public async Task<Shift?> GetMyTodayShiftAsync(int driverId)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            var response = await client.GetAsync($"/api/shifts?driverId={driverId}&date={today}&_t={DateTime.UtcNow.Ticks}");

            if (response.IsSuccessStatusCode)
            {
                var shifts = await response.Content.ReadFromJsonAsync<List<Shift>>(JsonOptions);
                return shifts?.FirstOrDefault();
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Şoför kendi vardiyasının kazanç ve yakıt bilgisini günceller (PATCH).
    /// </summary>
    public async Task<(bool Success, string Message)> UpdateReportAsync(int shiftId, decimal totalIncome, decimal fuelExpense)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var payload = new { TotalIncome = totalIncome, FuelExpense = fuelExpense };
            var response = await client.PatchAsJsonAsync($"/api/shifts/{shiftId}/report", payload);

            if (response.IsSuccessStatusCode)
                return (true, "Vardiya bilgileri güncellendi.");

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Hata: {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı hatası: {ex.Message}");
        }
    }

    /// <summary>
    /// Günlük özet raporu getirir.
    /// </summary>
    public async Task<JsonElement?> GetDailySummaryAsync(DateTime date)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.GetAsync($"/api/reports/daily-summary?date={date:yyyy-MM-dd}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<JsonElement>(json);
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Aylık özet raporu getirir.
    /// </summary>
    public async Task<JsonElement?> GetMonthlySummaryAsync(int year, int month)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.GetAsync($"/api/reports/monthly-summary?year={year}&month={month}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<JsonElement>(json);
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Şoför bazında dönemsel rapor getirir.
    /// </summary>
    public async Task<JsonElement?> GetDriverSummaryAsync(int driverId, DateTime startDate, DateTime endDate)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.GetAsync(
                $"/api/reports/driver-summary/{driverId}?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<JsonElement>(json);
            }

            return null;
        }
        catch
        {
            return null;
        }
    }
}
