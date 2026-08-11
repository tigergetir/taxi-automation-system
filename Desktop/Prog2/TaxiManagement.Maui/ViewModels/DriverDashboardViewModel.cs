using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Core.Models;
using TaxiManagement.Maui.Helpers;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

/// <summary>
/// Şoför paneli ViewModel.
/// Şoför giriş yaptığında bugünkü vardiyasını ve kazanç/yakıt giriş formunu gösterir.
/// </summary>
public partial class DriverDashboardViewModel : BaseViewModel
{
    private readonly ShiftApiService _shiftService;
    private readonly AuthApiService _authService;

    [ObservableProperty]
    private Shift? _todayShift;

    [ObservableProperty]
    private bool _hasShift;

    [ObservableProperty]
    private string _incomeText = "0";

    [ObservableProperty]
    private string _fuelText = "0";

    [ObservableProperty]
    private string _driverName = string.Empty;

    [ObservableProperty]
    private string _currentDate = DateTime.Now.ToString("dd MMMM yyyy, dddd");

    public DriverDashboardViewModel()
    {
        _shiftService = new ShiftApiService();
        _authService = new AuthApiService();
        Title = "Şoför Paneli";
        DriverName = SessionManager.FullName;
    }

    /// <summary>
    /// Bugünkü vardiyayı yükler.
    /// </summary>
    [RelayCommand]
    private async Task LoadTodayShiftAsync()
    {
        IsBusy = true;
        ClearMessage();

        try
        {
            DriverName = SessionManager.FullName;
            CurrentDate = DateTime.Now.ToString("dd MMMM yyyy, dddd");

            var driverId = SessionManager.DriverId;
            if (driverId == null)
            {
                ShowMessage("Şoför kaydı bulunamadı. Lütfen admin ile iletişime geçin.", true);
                HasShift = false;
                return;
            }

            TodayShift = await _shiftService.GetMyTodayShiftAsync(driverId.Value);
            HasShift = TodayShift != null;

            if (HasShift && TodayShift != null)
            {
                IncomeText = TodayShift.TotalIncome.ToString("F2");
                FuelText = TodayShift.FuelExpense.ToString("F2");
            }
            else
            {
                ShowMessage("Bugün için atanmış bir vardiya bulunamadı.", false);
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
    /// Şoför kazanç ve yakıt bilgisini kaydeder.
    /// </summary>
    [RelayCommand]
    private async Task SaveReportAsync()
    {
        if (TodayShift == null)
        {
            ShowMessage("Kaydedilecek vardiya bulunamadı.", true);
            return;
        }

        if (!decimal.TryParse(IncomeText.Replace(',', '.'),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture,
            out decimal income) || income < 0)
        {
            ShowMessage("Geçerli bir kazanç tutarı giriniz.", true);
            return;
        }

        if (!decimal.TryParse(FuelText.Replace(',', '.'),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture,
            out decimal fuel) || fuel < 0)
        {
            ShowMessage("Geçerli bir yakıt gideri giriniz.", true);
            return;
        }

        IsBusy = true;

        try
        {
            var (success, message) = await _shiftService.UpdateReportAsync(TodayShift.Id, income, fuel);

            if (success)
            {
                TodayShift.TotalIncome = income;
                TodayShift.FuelExpense = fuel;
                ShowMessage($"✅ Kaydedildi! Kazanç: ₺{income:N2} | Yakıt: ₺{fuel:N2}");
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
    /// Çıkış yapar, login sayfasına yönlendirir.
    /// </summary>
    [RelayCommand]
    private async Task LogoutAsync()
    {
        await _authService.LogoutAsync();
        await Shell.Current.GoToAsync("//login");
    }
}
