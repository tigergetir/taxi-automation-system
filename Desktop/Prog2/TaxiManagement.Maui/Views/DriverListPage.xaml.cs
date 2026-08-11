using TaxiManagement.Maui.ViewModels;

namespace TaxiManagement.Maui.Views;

public partial class DriverListPage : ContentPage
{
    public DriverListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is DriverListViewModel vm)
            await vm.LoadDriversCommand.ExecuteAsync(null);
    }
}
