using System.Net.Http.Json;
using System.Text.Json;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Models;
using TaxiManagement.Maui.Helpers;

namespace TaxiManagement.Maui.Services;

/// <summary>
/// Taksi (araç) API servisi.
/// CRUD ve filtreleme işlemlerini API'ye iletir.
/// </summary>
public class TaxiApiService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<List<Taxi>> GetAllAsync(string? plateNumber = null, string? brand = null, bool? isActive = null)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();

            var queryParams = new List<string>();
            if (!string.IsNullOrWhiteSpace(plateNumber)) queryParams.Add($"plateNumber={Uri.EscapeDataString(plateNumber)}");
            if (!string.IsNullOrWhiteSpace(brand)) queryParams.Add($"brand={Uri.EscapeDataString(brand)}");
            if (isActive.HasValue) queryParams.Add($"isActive={isActive.Value}");
            queryParams.Add($"_t={DateTime.UtcNow.Ticks}");

            var query = "?" + string.Join("&", queryParams);
            var response = await client.GetAsync($"/api/taxis{query}");

            if (response.IsSuccessStatusCode)
            {
                var taxis = await response.Content.ReadFromJsonAsync<List<Taxi>>(JsonOptions);
                return taxis ?? new List<Taxi>();
            }

            return new List<Taxi>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"TaxiApiService.GetAllAsync ERROR: {ex.Message}");
            return new List<Taxi>();
        }
    }

    public async Task<Taxi?> GetByIdAsync(int id)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.GetAsync($"/api/taxis/{id}");

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Taxi>(JsonOptions);

            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<(bool Success, string Message)> CreateAsync(TaxiDto dto)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.PostAsJsonAsync("/api/taxis", dto);

            if (response.IsSuccessStatusCode)
                return (true, "Araç başarıyla eklendi.");

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Hata: {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı hatası: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> UpdateAsync(int id, TaxiDto dto)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.PutAsJsonAsync($"/api/taxis/{id}", dto);

            if (response.IsSuccessStatusCode)
                return (true, "Araç başarıyla güncellendi.");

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
            var response = await client.DeleteAsync($"/api/taxis/{id}");

            if (response.IsSuccessStatusCode)
                return (true, "Araç başarıyla silindi.");

            return (false, "Araç silinemedi.");
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı hatası: {ex.Message}");
        }
    }
}
