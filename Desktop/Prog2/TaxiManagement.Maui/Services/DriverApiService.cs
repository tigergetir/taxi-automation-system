using System.Net.Http.Json;
using System.Text.Json;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Models;
using TaxiManagement.Maui.Helpers;

namespace TaxiManagement.Maui.Services;

/// <summary>
/// Şoför API servisi.
/// CRUD ve filtreleme işlemlerini API'ye iletir.
/// </summary>
public class DriverApiService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<List<Driver>> GetAllAsync(string? name = null, string? licenseNumber = null, bool? isActive = null)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();

            var queryParams = new List<string>();
            if (!string.IsNullOrWhiteSpace(name)) queryParams.Add($"name={Uri.EscapeDataString(name)}");
            if (!string.IsNullOrWhiteSpace(licenseNumber)) queryParams.Add($"licenseNumber={Uri.EscapeDataString(licenseNumber)}");
            if (isActive.HasValue) queryParams.Add($"isActive={isActive.Value}");

            queryParams.Add($"_t={DateTime.UtcNow.Ticks}");
            var query = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
            var response = await client.GetAsync($"/api/drivers{query}");

            if (response.IsSuccessStatusCode)
            {
                var drivers = await response.Content.ReadFromJsonAsync<List<Driver>>(JsonOptions);
                return drivers ?? new List<Driver>();
            }

            return new List<Driver>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"GetAllAsync ERROR: {ex.Message}");
            return new List<Driver>();
        }
    }

    public async Task<Driver?> GetByIdAsync(int id)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.GetAsync($"/api/drivers/{id}");

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Driver>(JsonOptions);

            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<(bool Success, string Message)> CreateAsync(DriverDto dto)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.PostAsJsonAsync("/api/drivers", dto);

            if (response.IsSuccessStatusCode)
                return (true, "Şoför başarıyla eklendi.");

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Hata: {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı hatası: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> UpdateAsync(int id, DriverDto dto)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.PutAsJsonAsync($"/api/drivers/{id}", dto);

            if (response.IsSuccessStatusCode)
                return (true, "Şoför başarıyla güncellendi.");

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
            var response = await client.DeleteAsync($"/api/drivers/{id}");

            if (response.IsSuccessStatusCode)
                return (true, "Şoför başarıyla silindi.");

            return (false, "Şoför silinemedi.");
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı hatası: {ex.Message}");
        }
    }
}
