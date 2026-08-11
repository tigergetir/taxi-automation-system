using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Core.Models;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

/// <summary>
/// Araç listeleme ViewModel.
/// CollectionView için ObservableCollection, filtreleme ve silme işlemleri.
/// </summary>
public partial class TaxiListViewModel : BaseViewModel
{
    private readonly TaxiApiService _taxiService;

    [ObservableProperty]
    private ObservableCollection<Taxi> _taxis = new();

    // Filtreleme alanları
    [ObservableProperty]
    private string _filterPlate = string.Empty;

    [ObservableProperty]
    private string _filterBrand = string.Empty;

    [ObservableProperty]
    private bool _filterActiveOnly;

    [ObservableProperty]
    private Taxi? _selectedTaxi;

    public TaxiListViewModel()
    {
        _taxiService = new TaxiApiService();
        Title = "Araçlar";
    }

    /// <summary>
    /// Araç listesini API'den yükler. LINQ filtreleme query string ile yapılır.
    /// </summary>
    [RelayCommand]
    private async Task LoadTaxisAsync()
    {
        IsBusy = true;
        ClearMessage();

        try
        {
            var plateFilter = string.IsNullOrWhiteSpace(FilterPlate) ? null : FilterPlate;
            var brandFilter = string.IsNullOrWhiteSpace(FilterBrand) ? null : FilterBrand;
            bool? activeFilter = FilterActiveOnly ? true : null;

            var taxis = await _taxiService.GetAllAsync(plateFilter, brandFilter, activeFilter);

            Taxis.Clear();
            foreach (var taxi in taxis)
            {
                Taxis.Add(taxi);
            }

            ShowMessage($"{Taxis.Count} araç listelendi.");
        }
        catch (Exception ex)
        {
            ShowMessage($"Araçlar yüklenirken hata: {ex.Message}", true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Filtreleri uygular ve listeyi yeniler.
    /// </summary>
    [RelayCommand]
    private async Task ApplyFilterAsync()
    {
        await LoadTaxisAsync();
    }

    /// <summary>
    /// Filtreleri temizler.
    /// </summary>
    [RelayCommand]
    private async Task ClearFilterAsync()
    {
        FilterPlate = string.Empty;
        FilterBrand = string.Empty;
        FilterActiveOnly = false;
        await LoadTaxisAsync();
    }

    /// <summary>
    /// Seçili aracı siler. SwipeView ile kullanılabilir.
    /// </summary>
    [RelayCommand]
    private async Task DeleteTaxiAsync(Taxi taxi)
    {
        if (taxi == null) return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Silme Onayı",
            $"{taxi.PlateNumber} plakalı aracı silmek istediğinize emin misiniz?",
            "Evet", "Hayır");

        if (!confirm) return;

        IsBusy = true;

        try
        {
            var (success, message) = await _taxiService.DeleteAsync(taxi.Id);

            if (success)
            {
                Taxis.Remove(taxi);
                ShowMessage($"{taxi.PlateNumber} silindi.");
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

    /// <summary>
    /// Yeni araç ekleme sayfasına gider.
    /// </summary>
    [RelayCommand]
    private async Task AddTaxiAsync()
    {
        await Shell.Current.GoToAsync("addtaxi");
    }

    /// <summary>
    /// Seçili araç düzenleme sayfasına gider.
    /// </summary>
    [RelayCommand]
    private async Task EditTaxiAsync(Taxi taxi)
    {
        if (taxi == null) return;
        await Shell.Current.GoToAsync($"taxidetail?id={taxi.Id}");
    }
}
