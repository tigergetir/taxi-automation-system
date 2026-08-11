using System.Net.Http.Json;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Maui.Helpers;

namespace TaxiManagement.Maui.Services;

/// <summary>
/// Kimlik doğrulama API servisi.
/// Login, Logout ve Şifre Değiştirme işlemlerini API'ye iletir.
/// </summary>
public class AuthApiService
{
    /// <summary>
    /// Kullanıcı girişi yapar. Başarılı ise SessionManager'a bilgileri set eder.
    /// </summary>
    public async Task<(bool Success, string Message)> LoginAsync(string username, string password)
    {
        try
        {
            using var client = new HttpClient { BaseAddress = new Uri(ApiSettings.BaseUrl) };

            var request = new LoginRequest
            {
                Username = username,
                Password = password
            };

            var response = await client.PostAsJsonAsync("/api/auth/login", request);

            if (response.IsSuccessStatusCode)
            {
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (loginResponse != null)
                {
                    SessionManager.SetSession(
                        loginResponse.UserId,
                        loginResponse.Username,
                        loginResponse.FullName,
                        loginResponse.Role,
                        loginResponse.Token,
                        loginResponse.DriverId
                    );
                    return (true, "Giriş başarılı.");
                }
            }

            return (false, "Kullanıcı adı veya şifre hatalı.");
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı hatası: {ex.Message}");
        }
    }

    /// <summary>
    /// Çıkış yapar. SessionManager'ı temizler.
    /// </summary>
    public async Task LogoutAsync()
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();
            await client.PostAsync("/api/auth/logout", null);
        }
        catch { /* Logout hatası önemsiz */ }
        finally
        {
            SessionManager.ClearSession();
        }
    }

    /// <summary>
    /// Şifre değiştirir.
    /// </summary>
    public async Task<(bool Success, string Message)> ChangePasswordAsync(string currentPassword, string newPassword, string confirmPassword)
    {
        try
        {
            using var client = ApiSettings.CreateAuthorizedClient();

            var request = new ChangePasswordRequest
            {
                CurrentPassword = currentPassword,
                NewPassword = newPassword,
                ConfirmNewPassword = confirmPassword
            };

            var response = await client.PostAsJsonAsync("/api/auth/change-password", request);

            if (response.IsSuccessStatusCode)
                return (true, "Şifre başarıyla değiştirildi.");

            var error = await response.Content.ReadAsStringAsync();
            return (false, error);
        }
        catch (Exception ex)
        {
            return (false, $"Bağlantı hatası: {ex.Message}");
        }
    }
}
