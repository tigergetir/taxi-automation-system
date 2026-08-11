namespace TaxiManagement.Maui.Helpers;

/// <summary>
/// API base URL ve HTTP ayarlarını tutan statik sınıf.
/// </summary>
public static class ApiSettings
{
    // Masaüstü uygulama için localhost
    public static string BaseUrl { get; set; } = "http://localhost:5135";

    /// <summary>
    /// Yetkilendirme header'ı ile yapılandırılmış HttpClient döner.
    /// </summary>
    public static HttpClient CreateAuthorizedClient()
    {
        var client = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };

        // HttpClient caching issue fix (Windows)
        client.DefaultRequestHeaders.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue 
        { 
            NoCache = true 
        };

        if (!string.IsNullOrEmpty(SessionManager.Token))
        {
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", SessionManager.Token);
        }

        return client;
    }
}
