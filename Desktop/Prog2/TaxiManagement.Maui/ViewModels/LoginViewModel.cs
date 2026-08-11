using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Maui.Helpers;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

/// <summary>
/// Login ekranı ViewModel.
/// Kullanıcı adı ve şifre ile giriş yapar.
/// Validation uygulanır.
/// </summary>
public partial class LoginViewModel : BaseViewModel
{
    private readonly AuthApiService _authService;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    public LoginViewModel()
    {
        _authService = new AuthApiService();
        Title = "Taksi Yönetim Sistemi - Giriş";
    }

    /// <summary>
    /// Giriş işlemini gerçekleştirir. Validation kontrolü yapılır.
    /// </summary>
    [RelayCommand]
    private async Task LoginAsync()
    {
        ClearMessage();

        // Validation
        if (string.IsNullOrWhiteSpace(Username))
        {
            ShowMessage("Kullanıcı adı boş bırakılamaz.", true);
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ShowMessage("Şifre boş bırakılamaz.", true);
            return;
        }

        if (Password.Length < 6)
        {
            ShowMessage("Şifre en az 6 karakter olmalıdır.", true);
            return;
        }

        IsBusy = true;

        try
        {
            var (success, message) = await _authService.LoginAsync(Username, Password);

            if (success)
            {
                // Role'e göre yönlendir
                if (SessionManager.Role == "Driver")
                    await Shell.Current.GoToAsync("//driverdashboard");
                else
                    await Shell.Current.GoToAsync("//dashboard");
            }
            else
            {
                ShowMessage(message, true);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
