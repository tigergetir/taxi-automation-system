using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Models;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

/// <summary>
/// Vardiya ekleme/düzenleme ViewModel.
/// Picker (araç/şoför seçimi), DatePicker, TimePicker bağlama noktaları.
/// Validation uygulanır.
/// </summary>
[QueryProperty(nameof(ShiftId), "id")]
public partial class ShiftDetailViewModel : BaseViewModel
{
    private readonly ShiftApiService _shiftService;
    private readonly TaxiApiService _taxiService;
    private readonly DriverApiService _driverService;

    [ObservableProperty]
    private int _shiftId;

    // Picker verileri
    [ObservableProperty]
    private ObservableCollection<Taxi> _availableTaxis = new();

    [ObservableProperty]
    private ObservableCollection<Driver> _availableDrivers = new();

    [ObservableProperty]
    private Taxi? _selectedTaxi;

    [ObservableProperty]
    private Driver? _selectedDriver;

    // DatePicker ve TimePicker bağlama
    [ObservableProperty]
    private DateTime _shiftDate = DateTime.Today;

    [ObservableProperty]
    private TimeSpan _startTime = new(8, 0, 0);

    [ObservableProperty]
    private TimeSpan _endTime = new(16, 0, 0);

    [ObservableProperty]
    private bool _hasEndTime = true;

    // Kazanç/Gider
    [ObservableProperty]
    private string _totalIncomeText = "0";

    [ObservableProperty]
    private string _fuelExpenseText = "0";

    [ObservableProperty]
    private string _notes = string.Empty;

    [ObservableProperty]
    private bool _isEditMode;

    public ShiftDetailViewModel()
    {
        _shiftService = new ShiftApiService();
        _taxiService = new TaxiApiService();
        _driverService = new DriverApiService();
        Title = "Yeni Vardiya";
    }

    /// <summary>
    /// Picker verilerini yükler (Araçlar ve Şoförler).
    /// </summary>
    [RelayCommand]
    private async Task LoadPickerDataAsync()
    {
        try
        {
            var taxis = await _taxiService.GetAllAsync(isActive: true);
            AvailableTaxis.Clear();
            foreach (var taxi in taxis)
                AvailableTaxis.Add(taxi);

            var drivers = await _driverService.GetAllAsync(isActive: true);
            AvailableDrivers.Clear();
            foreach (var driver in drivers)
                AvailableDrivers.Add(driver);
        }
        catch { }
    }

    /// <summary>
    /// Düzenleme modunda mevcut vardiya bilgilerini yükler.
    /// </summary>
    [RelayCommand]
    private async Task LoadShiftAsync()
    {
        if (ShiftId <= 0) return;

        IsBusy = true;
        IsEditMode = true;
        Title = "Vardiya Düzenle";

        try
        {
            await LoadPickerDataAsync();

            var shift = await _shiftService.GetByIdAsync(ShiftId);
            if (shift != null)
            {
                ShiftDate = shift.ShiftDate;
                StartTime = shift.StartTime;

                if (shift.EndTime.HasValue)
                {
                    HasEndTime = true;
                    EndTime = shift.EndTime.Value;
                }
                else
                {
                    HasEndTime = false;
                }

                TotalIncomeText = shift.TotalIncome.ToString("F2");
                FuelExpenseText = shift.FuelExpense.ToString("F2");
                Notes = shift.Notes ?? string.Empty;

                // Picker seçimlerini set et
                SelectedTaxi = AvailableTaxis.FirstOrDefault(t => t.Id == shift.TaxiId);
                SelectedDriver = AvailableDrivers.FirstOrDefault(d => d.Id == shift.DriverId);
            }
        }
        catch (Exception ex)
        {
            ShowMessage($"Vardiya yüklenirken hata: {ex.Message}", true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Kaydet — Validation sonrası API'ye gönderir.
    /// </summary>
    [RelayCommand]
    private async Task SaveAsync()
    {
        ClearMessage();

        // Validation
        if (SelectedTaxi == null)
        {
            ShowMessage("Lütfen bir araç seçiniz.", true);
            return;
        }

        if (SelectedDriver == null)
        {
            ShowMessage("Lütfen bir şoför seçiniz.", true);
            return;
        }

        if (!decimal.TryParse(TotalIncomeText, out decimal totalIncome) || totalIncome < 0)
        {
            ShowMessage("Geçerli bir toplam kazanç giriniz.", true);
            return;
        }

        if (!decimal.TryParse(FuelExpenseText, out decimal fuelExpense) || fuelExpense < 0)
        {
            ShowMessage("Geçerli bir yakıt gideri giriniz.", true);
            return;
        }

        IsBusy = true;

        try
        {
            var dto = new ShiftDto
            {
                TaxiId = SelectedTaxi.Id,
                DriverId = SelectedDriver.Id,
                ShiftDate = ShiftDate,
                StartTime = StartTime,
                EndTime = HasEndTime ? EndTime : null,
                TotalIncome = totalIncome,
                FuelExpense = fuelExpense,
                Notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim()
            };

            (bool success, string message) result;

            if (IsEditMode)
                result = await _shiftService.UpdateAsync(ShiftId, dto);
            else
                result = await _shiftService.CreateAsync(dto);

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
