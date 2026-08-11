using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

public partial class AddTaxiViewModel : BaseViewModel
{
    private readonly TaxiApiService _taxiApiService;
    private readonly DriverApiService _driverApiService;

    [ObservableProperty]
    private string _plateNumber = string.Empty;

    [ObservableProperty]
    private string _brand = string.Empty;

    [ObservableProperty]
    private string _model = string.Empty;

    [ObservableProperty]
    private int? _year;

    [ObservableProperty]
    private string? _color;

    [ObservableProperty]
    private System.Collections.ObjectModel.ObservableCollection<Core.Models.Driver> _drivers = new();

    [ObservableProperty]
    private Core.Models.Driver? _selectedDriver;

    public AddTaxiViewModel()
    {
        _taxiApiService = new TaxiApiService();
        _driverApiService = new DriverApiService();
        Title = "Yeni Araç Ekle";
    }

    [RelayCommand]
    private async Task LoadDriversAsync()
    {
        try
        {
            var driversList = await _driverApiService.GetAllAsync(isActive: true);
            Drivers.Clear();
            foreach (var driver in driversList)
            {
                Drivers.Add(driver);
            }
        }
        catch { }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ClearMessage();

        // Basit Validation
        if (string.IsNullOrWhiteSpace(PlateNumber) || string.IsNullOrWhiteSpace(Brand) || string.IsNullOrWhiteSpace(Model))
        {
            ShowMessage("Lütfen Plaka, Marka ve Model alanlarını doldurun.", true);
            return;
        }

        if (Year == null || Year < 1990 || Year > 2100)
        {
            ShowMessage("Geçerli bir model yılı giriniz.", true);
            return;
        }

        IsBusy = true;

        try
        {
            var dto = new TaxiDto
            {
                PlateNumber = PlateNumber,
                Brand = Brand,
                Model = Model,
                Year = Year.Value,
                Color = Color,
                IsActive = true,
                DriverId = SelectedDriver?.Id
            };

            var (success, message) = await _taxiApiService.CreateAsync(dto);

            if (success)
            {
                // Başarılıysa bir önceki sayfaya dön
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
        // İptal edip geri dön
        await Shell.Current.GoToAsync("..");
    }
}
