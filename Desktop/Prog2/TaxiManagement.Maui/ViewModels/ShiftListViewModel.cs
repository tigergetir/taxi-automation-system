using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Core.Models;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

/// <summary>
/// Vardiya listeleme ViewModel.
/// CollectionView, DatePicker ve Picker filtreleme için kullanılır.
/// </summary>
public partial class ShiftListViewModel : BaseViewModel
{
    private readonly ShiftApiService _shiftService;
    private readonly TaxiApiService _taxiService;
    private readonly DriverApiService _driverService;

    [ObservableProperty]
    private ObservableCollection<Shift> _shifts = new();

    // Picker için araç ve şoför listeleri
    [ObservableProperty]
    private ObservableCollection<Taxi> _availableTaxis = new();

    [ObservableProperty]
    private ObservableCollection<Driver> _availableDrivers = new();

    // Filtre alanları
    [ObservableProperty]
    private DateTime? _filterDate;

    [ObservableProperty]
    private Taxi? _filterTaxi;

    [ObservableProperty]
    private Driver? _filterDriver;

    public ShiftListViewModel()
    {
        _shiftService = new ShiftApiService();
        _taxiService = new TaxiApiService();
        _driverService = new DriverApiService();
        Title = "Vardiyalar";
    }

    /// <summary>
    /// Picker'lar için araç ve şoför listelerini yükler.
    /// </summary>
    [RelayCommand]
    private async Task LoadPickerDataAsync()
    {
        try
        {
            var taxis = await _taxiService.GetAllAsync();
            AvailableTaxis.Clear();
            foreach (var taxi in taxis)
                AvailableTaxis.Add(taxi);

            var drivers = await _driverService.GetAllAsync();
            AvailableDrivers.Clear();
            foreach (var driver in drivers)
                AvailableDrivers.Add(driver);
        }
        catch { /* Picker data yükleme hatası önemsiz */ }
    }

    [RelayCommand]
    private async Task LoadShiftsAsync()
    {
        IsBusy = true;
        ClearMessage();

        try
        {
            var shifts = await _shiftService.GetAllAsync(
                FilterDate,
                FilterDriver?.Id,
                FilterTaxi?.Id);

            Shifts.Clear();
            foreach (var shift in shifts)
            {
                Shifts.Add(shift);
            }

            ShowMessage($"{Shifts.Count} vardiya listelendi.");
        }
        catch (Exception ex)
        {
            ShowMessage($"Vardiyalar yüklenirken hata: {ex.Message}", true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ApplyFilterAsync() => await LoadShiftsAsync();

    [RelayCommand]
    private async Task ClearFilterAsync()
    {
        FilterDate = null;
        FilterTaxi = null;
        FilterDriver = null;
        await LoadShiftsAsync();
    }

    [RelayCommand]
    private async Task DeleteShiftAsync(Shift shift)
    {
        if (shift == null) return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Silme Onayı",
            $"{shift.ShiftDate:dd.MM.yyyy} tarihli vardiyayı silmek istediğinize emin misiniz?",
            "Evet", "Hayır");

        if (!confirm) return;

        IsBusy = true;

        try
        {
            var (success, message) = await _shiftService.DeleteAsync(shift.Id);

            if (success)
            {
                Shifts.Remove(shift);
                ShowMessage("Vardiya silindi.");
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
    private async Task AddShiftAsync()
    {
        await Shell.Current.GoToAsync("shiftdetail");
    }

    [RelayCommand]
    private async Task EditShiftAsync(Shift shift)
    {
        if (shift == null) return;
        await Shell.Current.GoToAsync($"shiftdetail?id={shift.Id}");
    }
}
