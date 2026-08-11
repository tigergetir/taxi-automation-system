namespace TaxiManagement.Maui.Helpers;

/// <summary>
/// Oturum bilgilerini yöneten statik sınıf.
/// JWT Token ve kullanıcı bilgilerini tutar.
/// Encapsulation prensibi uygulanır.
/// </summary>
public static class SessionManager
{
    private static string _token = string.Empty;
    private static int _userId;
    private static string _username = string.Empty;
    private static string _fullName = string.Empty;
    private static string _role = string.Empty;
    private static bool _isLoggedIn;
    private static int? _driverId;

    public static string Token
    {
        get => _token;
        private set => _token = value;
    }

    public static int UserId
    {
        get => _userId;
        private set => _userId = value;
    }

    public static string Username
    {
        get => _username;
        private set => _username = value;
    }

    public static string FullName
    {
        get => _fullName;
        private set => _fullName = value;
    }

    public static string Role
    {
        get => _role;
        private set => _role = value;
    }

    public static bool IsLoggedIn
    {
        get => _isLoggedIn;
        private set => _isLoggedIn = value;
    }

    public static int? DriverId
    {
        get => _driverId;
        private set => _driverId = value;
    }

    /// <summary>
    /// Başarılı giriş sonrası oturum bilgilerini set eder.
    /// </summary>
    public static void SetSession(int userId, string username, string fullName, string role, string token, int? driverId = null)
    {
        UserId = userId;
        Username = username;
        FullName = fullName;
        Role = role;
        Token = token;
        IsLoggedIn = true;
        DriverId = driverId;
    }

    /// <summary>
    /// Çıkış işleminde oturum bilgilerini temizler.
    /// </summary>
    public static void ClearSession()
    {
        UserId = 0;
        Username = string.Empty;
        FullName = string.Empty;
        Role = string.Empty;
        Token = string.Empty;
        IsLoggedIn = false;
        DriverId = null;
    }
}
