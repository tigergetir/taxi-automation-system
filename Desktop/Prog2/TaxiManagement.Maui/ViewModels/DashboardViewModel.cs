using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Maui.Helpers;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

/// <summary>
/// Ana sayfa / Dashboard ViewModel.
/// Oturum bilgileri, günlük istatistikler ve navigasyon.
/// </summary>
public partial class DashboardViewModel : BaseViewModel
{
    private readonly ShiftApiService _shiftService;
    private readonly AuthApiService _authService;

    [ObservableProperty]
    private string _welcomeMessage = string.Empty;

    [ObservableProperty]
    private string _currentDate = DateTime.Now.ToString("dd MMMM yyyy, dddd");

    [ObservableProperty]
    private int _todayShiftCount;

    [ObservableProperty]
    private decimal _todayTotalIncome;

    [ObservableProperty]
    private decimal _todayTotalExpense;

    [ObservableProperty]
    private decimal _todayNetIncome;

    [ObservableProperty]
    private int _todayDriverCount;

    [ObservableProperty]
    private int _todayTaxiCount;

    [ObservableProperty]
    private decimal _monthlyTotalIncome;

    public DashboardViewModel()
    {
        _shiftService = new ShiftApiService();
        _authService = new AuthApiService();
        Title = "Ana Sayfa";
        WelcomeMessage = $"Hoş geldiniz, {SessionManager.FullName}";
    }

    /// <summary>
    /// Sayfa gösterildiğinde günlük istatistikleri yükler.
    /// </summary>
    [RelayCommand]
    private async Task LoadDashboardAsync()
    {
        IsBusy = true;

        try
        {
            WelcomeMessage = $"Hoş geldiniz, {SessionManager.FullName}";
            CurrentDate = DateTime.Now.ToString("dd MMMM yyyy, dddd");

            var summary = await _shiftService.GetDailySummaryAsync(DateTime.Today);

            if (summary.HasValue)
            {
                var json = summary.Value;

                if (json.TryGetProperty("totalShifts", out var shifts))
                    TodayShiftCount = shifts.GetInt32();

                if (json.TryGetProperty("totalIncome", out var income))
                    TodayTotalIncome = income.GetDecimal();

                if (json.TryGetProperty("totalFuelExpense", out var expense))
                    TodayTotalExpense = expense.GetDecimal();

                if (json.TryGetProperty("netIncome", out var net))
                    TodayNetIncome = net.GetDecimal();

                if (json.TryGetProperty("driverCount", out var driverCount))
                    TodayDriverCount = driverCount.GetInt32();

                if (json.TryGetProperty("taxiCount", out var taxiCount))
                    TodayTaxiCount = taxiCount.GetInt32();
            }

            var monthlySummary = await _shiftService.GetMonthlySummaryAsync(DateTime.Today.Year, DateTime.Today.Month);
            if (monthlySummary.HasValue)
            {
                var jsonMonthly = monthlySummary.Value;
                if (jsonMonthly.TryGetProperty("totalIncome", out var mIncome))
                    MonthlyTotalIncome = mIncome.GetDecimal();
            }
        }
        catch (Exception ex)
        {
            ShowMessage($"Veriler yüklenirken hata: {ex.Message}", true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task NavigateToTaxisAsync()
    {
        await Shell.Current.GoToAsync("//taxis");
    }

    [RelayCommand]
    private async Task NavigateToDriversAsync()
    {
        await Shell.Current.GoToAsync("//drivers");
    }

    [RelayCommand]
    private async Task NavigateToShiftsAsync()
    {
        await Shell.Current.GoToAsync("//shifts");
    }

    [RelayCommand]
    private async Task NavigateToUsersAsync()
    {
        await Shell.Current.GoToAsync("//users");
    }

    [RelayCommand]
    private async Task NavigateToChangePasswordAsync()
    {
        await Shell.Current.GoToAsync("changepassword");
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
