using TaxiManagement.Maui.ViewModels;

namespace TaxiManagement.Maui.Views;

public partial class TaxiListPage : ContentPage
{
    public TaxiListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is TaxiListViewModel vm)
        {
            await vm.LoadTaxisCommand.ExecuteAsync(null);
        }
    }
}
