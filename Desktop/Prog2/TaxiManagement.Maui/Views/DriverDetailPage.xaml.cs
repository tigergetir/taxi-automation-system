using TaxiManagement.Maui.ViewModels;

namespace TaxiManagement.Maui.Views;

public partial class DriverDetailPage : ContentPage
{
    public DriverDetailPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is DriverDetailViewModel vm)
            await vm.LoadDriverCommand.ExecuteAsync(null);
    }
}
