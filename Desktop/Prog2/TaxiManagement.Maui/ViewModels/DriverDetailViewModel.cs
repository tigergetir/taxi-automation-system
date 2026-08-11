using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

/// <summary>
/// Şoför ekleme/düzenleme ViewModel.
/// DatePicker için HireDate bağlama.
/// Validation uygulanır.
/// </summary>
[QueryProperty(nameof(DriverId), "id")]
public partial class DriverDetailViewModel : BaseViewModel
{
    private readonly DriverApiService _driverService;

    [ObservableProperty]
    private int _driverId;

    [ObservableProperty]
    private string _firstName = string.Empty;

    [ObservableProperty]
    private string _lastName = string.Empty;

    [ObservableProperty]
    private string _phoneNumber = string.Empty;

    [ObservableProperty]
    private string _licenseNumber = string.Empty;

    [ObservableProperty]
    private DateTime _hireDate = DateTime.Today;

    [ObservableProperty]
    private bool _isActive = true;

    [ObservableProperty]
    private bool _isEditMode;

    public DriverDetailViewModel()
    {
        _driverService = new DriverApiService();
        Title = "Yeni Şoför";
    }

    [RelayCommand]
    private async Task LoadDriverAsync()
    {
        if (DriverId <= 0) return;

        IsBusy = true;
        IsEditMode = true;
        Title = "Şoför Düzenle";

        try
        {
            var driver = await _driverService.GetByIdAsync(DriverId);
            if (driver != null)
            {
                FirstName = driver.FirstName;
                LastName = driver.LastName;
                PhoneNumber = driver.PhoneNumber;
                LicenseNumber = driver.LicenseNumber;
                HireDate = driver.HireDate;
                IsActive = driver.IsActive;
            }
        }
        catch (Exception ex)
        {
            ShowMessage($"Şoför yüklenirken hata: {ex.Message}", true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Kaydet — Validation kontrolü sonrası API'ye gönderir.
    /// </summary>
    [RelayCommand]
    private async Task SaveAsync()
    {
        ClearMessage();

        // Validation
        if (string.IsNullOrWhiteSpace(FirstName))
        {
            ShowMessage("Ad boş bırakılamaz.", true);
            return;
        }

        if (string.IsNullOrWhiteSpace(LastName))
        {
            ShowMessage("Soyad boş bırakılamaz.", true);
            return;
        }

        if (string.IsNullOrWhiteSpace(PhoneNumber))
        {
            ShowMessage("Telefon numarası boş bırakılamaz.", true);
            return;
        }

        if (string.IsNullOrWhiteSpace(LicenseNumber))
        {
            ShowMessage("Ehliyet numarası boş bırakılamaz.", true);
            return;
        }

        if (LicenseNumber.Length > 20)
        {
            ShowMessage("Ehliyet numarası en fazla 20 karakter olabilir.", true);
            return;
        }

        IsBusy = true;

        try
        {
            var dto = new DriverDto
            {
                FirstName = FirstName.Trim(),
                LastName = LastName.Trim(),
                PhoneNumber = PhoneNumber.Trim(),
                LicenseNumber = LicenseNumber.Trim(),
                HireDate = HireDate,
                IsActive = IsActive
            };

            (bool success, string message) result;

            if (IsEditMode)
                result = await _driverService.UpdateAsync(DriverId, dto);
            else
                result = await _driverService.CreateAsync(dto);

            if (result.success)
            {
                await Shell.Current.DisplayAlert("Başarılı", "Kayıt işlemi başarıyla tamamlandı.", "Tamam");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                ShowMessage(result.message, true);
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
