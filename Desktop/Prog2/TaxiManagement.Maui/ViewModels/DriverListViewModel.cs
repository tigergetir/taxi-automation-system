using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Core.Models;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

/// <summary>
/// Şoför listeleme ViewModel.
/// CollectionView için ObservableCollection, filtreleme ve SwipeView silme.
/// </summary>
public partial class DriverListViewModel : BaseViewModel
{
    private readonly DriverApiService _driverService;

    [ObservableProperty]
    private ObservableCollection<Driver> _drivers = new();

    [ObservableProperty]
    private string _filterName = string.Empty;

    [ObservableProperty]
    private string _filterLicense = string.Empty;

    [ObservableProperty]
    private bool _filterActiveOnly;

    public DriverListViewModel()
    {
        _driverService = new DriverApiService();
        Title = "Şoförler";
    }

    [RelayCommand]
    private async Task LoadDriversAsync()
    {
        IsBusy = true;
        ClearMessage();

        try
        {
            var nameFilter = string.IsNullOrWhiteSpace(FilterName) ? null : FilterName;
            var licenseFilter = string.IsNullOrWhiteSpace(FilterLicense) ? null : FilterLicense;
            bool? activeFilter = FilterActiveOnly ? true : null;

            var drivers = await _driverService.GetAllAsync(nameFilter, licenseFilter, activeFilter);

            Drivers.Clear();
            foreach (var driver in drivers)
            {
                Drivers.Add(driver);
            }

            ShowMessage($"{Drivers.Count} şoför listelendi.");
        }
        catch (Exception ex)
        {
            ShowMessage($"Şoförler yüklenirken hata: {ex.Message}", true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ApplyFilterAsync() => await LoadDriversAsync();

    [RelayCommand]
    private async Task ClearFilterAsync()
    {
        FilterName = string.Empty;
        FilterLicense = string.Empty;
        FilterActiveOnly = false;
        await LoadDriversAsync();
    }

    [RelayCommand]
    private async Task DeleteDriverAsync(Driver driver)
    {
        if (driver == null) return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Silme Onayı",
            $"{driver.FirstName} {driver.LastName} isimli şoförü silmek istediğinize emin misiniz?",
            "Evet", "Hayır");

        if (!confirm) return;

        IsBusy = true;

        try
        {
            var (success, message) = await _driverService.DeleteAsync(driver.Id);

            if (success)
            {
                Drivers.Remove(driver);
                ShowMessage($"{driver.FirstName} {driver.LastName} silindi.");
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
    private async Task AddDriverAsync()
    {
        await Shell.Current.GoToAsync("adddriver");
    }

    [RelayCommand]
    private async Task EditDriverAsync(Driver driver)
    {
        if (driver == null) return;
        await Shell.Current.GoToAsync($"driverdetail?id={driver.Id}");
    }
}
