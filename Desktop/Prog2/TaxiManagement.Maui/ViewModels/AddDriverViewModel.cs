using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

public partial class AddDriverViewModel : BaseViewModel
{
    private readonly DriverApiService _driverApiService;

    [ObservableProperty]
    private string _firstName = string.Empty;

    [ObservableProperty]
    private string _lastName = string.Empty;

    [ObservableProperty]
    private string _phoneNumber = string.Empty;

    [ObservableProperty]
    private string _licenseNumber = string.Empty;

    public AddDriverViewModel()
    {
        _driverApiService = new DriverApiService();
        Title = "Yeni Şoför Ekle";
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ClearMessage();

        // Validation
        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) || 
            string.IsNullOrWhiteSpace(PhoneNumber) || string.IsNullOrWhiteSpace(LicenseNumber))
        {
            ShowMessage("Lütfen tüm alanları doldurun.", true);
            return;
        }

        IsBusy = true;

        try
        {
            var dto = new DriverDto
            {
                FirstName = FirstName,
                LastName = LastName,
                PhoneNumber = PhoneNumber,
                LicenseNumber = LicenseNumber,
                HireDate = DateTime.Now,
                IsActive = true
            };

            var (success, message) = await _driverApiService.CreateAsync(dto);

            if (success)
            {
                await Shell.Current.GoToAsync("..");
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
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
