using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

/// <summary>
/// Şifre değiştirme ViewModel.
/// Validation uygulanır.
/// </summary>
public partial class ChangePasswordViewModel : BaseViewModel
{
    private readonly AuthApiService _authService;

    [ObservableProperty]
    private string _currentPassword = string.Empty;

    [ObservableProperty]
    private string _newPassword = string.Empty;

    [ObservableProperty]
    private string _confirmNewPassword = string.Empty;

    public ChangePasswordViewModel()
    {
        _authService = new AuthApiService();
        Title = "Şifre Değiştir";
    }

    [RelayCommand]
    private async Task ChangePasswordAsync()
    {
        ClearMessage();

        // Validation
        if (string.IsNullOrWhiteSpace(CurrentPassword))
        {
            ShowMessage("Mevcut şifre boş bırakılamaz.", true);
            return;
        }

        if (string.IsNullOrWhiteSpace(NewPassword))
        {
            ShowMessage("Yeni şifre boş bırakılamaz.", true);
            return;
        }

        if (NewPassword.Length < 6)
        {
            ShowMessage("Yeni şifre en az 6 karakter olmalıdır.", true);
            return;
        }

        if (NewPassword != ConfirmNewPassword)
        {
            ShowMessage("Yeni şifreler eşleşmiyor.", true);
            return;
        }

        IsBusy = true;

        try
        {
            var (success, message) = await _authService.ChangePasswordAsync(
                CurrentPassword, NewPassword, ConfirmNewPassword);

            if (success)
            {
                ShowMessage(message);
                CurrentPassword = string.Empty;
                NewPassword = string.Empty;
                ConfirmNewPassword = string.Empty;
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

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
