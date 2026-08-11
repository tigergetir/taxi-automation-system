using System.Net.Http.Json;
using System.Text.Json;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Models;
using TaxiManagement.Maui.Helpers;

namespace TaxiManagement.Maui.Services;

/// <summary>
/// Kullanıcı yönetimi API servisi.
/// CRUD işlemlerini API'ye iletir.
/// </summary>
public class UserApiService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<List<User>> GetAllAsync()
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.GetAsync("/api/users");

            if (response.IsSuccessStatusCode)
            {
                var users = await response.Content.ReadFromJsonAsync<List<User>>(JsonOptions);
                return users ?? new List<User>();
            }

            return new List<User>();
        }
        catch
        {
            return new List<User>();
        }
    }

    public async Task<(bool Success, string Message)> CreateAsync(UserDto dto)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.PostAsJsonAsync("/api/users", dto);

            if (response.IsSuccessStatusCode)
                return (true, "Kullanıcı başarıyla eklendi.");

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Hata: {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı hatası: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> UpdateAsync(int id, UserUpdateDto dto)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            var response = await client.PutAsJsonAsync($"/api/users/{id}", dto);

            if (response.IsSuccessStatusCode)
                return (true, "Kullanıcı başarıyla güncellendi.");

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
            var response = await client.DeleteAsync($"/api/users/{id}");

            if (response.IsSuccessStatusCode)
                return (true, "Kullanıcı başarıyla silindi.");

            return (false, "Kullanıcı silinemedi.");
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı hatası: {ex.Message}");
        }
    }
}
