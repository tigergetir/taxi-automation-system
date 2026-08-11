using TaxiManagement.Maui.ViewModels;

namespace TaxiManagement.Maui.Views;

public partial class DriverDashboardPage : ContentPage
{
    public DriverDashboardPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is DriverDashboardViewModel vm)
            await vm.LoadTodayShiftCommand.ExecuteAsync(null);
    }
}
