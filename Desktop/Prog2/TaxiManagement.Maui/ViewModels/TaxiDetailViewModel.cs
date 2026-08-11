using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

/// <summary>
/// Araç ekleme/düzenleme ViewModel.
/// Picker, DatePicker, CheckBox kontrolleri için bağlama noktaları.
/// Validation uygulanır.
/// </summary>
[QueryProperty(nameof(TaxiId), "id")]
public partial class TaxiDetailViewModel : BaseViewModel
{
    private readonly TaxiApiService _taxiService;

    [ObservableProperty]
    private int _taxiId;

    [ObservableProperty]
    private string _plateNumber = string.Empty;

    [ObservableProperty]
    private string _brand = string.Empty;

    [ObservableProperty]
    private string _model = string.Empty;

    [ObservableProperty]
    private int _year = DateTime.Now.Year;

    [ObservableProperty]
    private string _color = string.Empty;

    [ObservableProperty]
    private bool _isActive = true;

    [ObservableProperty]
    private double? _currentLatitude;

    [ObservableProperty]
    private double? _currentLongitude;

    [ObservableProperty]
    private bool _isEditMode;

    public TaxiDetailViewModel()
    {
        _taxiService = new TaxiApiService();
        Title = "Yeni Araç";
    }

    /// <summary>
    /// Düzenleme modunda mevcut araç bilgilerini yükler.
    /// </summary>
    [RelayCommand]
    private async Task LoadTaxiAsync()
    {
        if (TaxiId <= 0) return;

        IsBusy = true;
        IsEditMode = true;
        Title = "Araç Düzenle";

        try
        {
            var taxi = await _taxiService.GetByIdAsync(TaxiId);
            if (taxi != null)
            {
                PlateNumber = taxi.PlateNumber;
                Brand = taxi.Brand;
                Model = taxi.Model;
                Year = taxi.Year;
                Color = taxi.Color ?? string.Empty;
                IsActive = taxi.IsActive;
                CurrentLatitude = taxi.CurrentLatitude;
                CurrentLongitude = taxi.CurrentLongitude;
            }
        }
        catch (Exception ex)
        {
            ShowMessage($"Araç yüklenirken hata: {ex.Message}", true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Araç kaydeder (ekleme veya güncelleme). Validation kontrolü yapılır.
    /// </summary>
    [RelayCommand]
    private async Task SaveAsync()
    {
        ClearMessage();

        // Validation
        if (string.IsNullOrWhiteSpace(PlateNumber))
        {
            ShowMessage("Plaka numarası boş bırakılamaz.", true);
            return;
        }

        if (PlateNumber.Length > 15)
        {
            ShowMessage("Plaka numarası en fazla 15 karakter olabilir.", true);
            return;
        }

        if (string.IsNullOrWhiteSpace(Brand))
        {
            ShowMessage("Marka boş bırakılamaz.", true);
            return;
        }

        if (string.IsNullOrWhiteSpace(Model))
        {
            ShowMessage("Model boş bırakılamaz.", true);
            return;
        }

        if (Year < 1990 || Year > 2100)
        {
            ShowMessage("Geçerli bir model yılı giriniz (1990-2100).", true);
            return;
        }

        IsBusy = true;

        try
        {
            var dto = new TaxiDto
            {
                PlateNumber = PlateNumber.Trim(),
                Brand = Brand.Trim(),
                Model = Model.Trim(),
                Year = Year,
                Color = string.IsNullOrWhiteSpace(Color) ? null : Color.Trim(),
                IsActive = IsActive,
                CurrentLatitude = CurrentLatitude,
                CurrentLongitude = CurrentLongitude
            };

            (bool success, string message) result;

            if (IsEditMode)
                result = await _taxiService.UpdateAsync(TaxiId, dto);
            else
                result = await _taxiService.CreateAsync(dto);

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
