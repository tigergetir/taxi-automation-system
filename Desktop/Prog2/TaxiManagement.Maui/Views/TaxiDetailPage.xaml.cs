using TaxiManagement.Maui.ViewModels;

namespace TaxiManagement.Maui.Views;

public partial class TaxiDetailPage : ContentPage
{
    public TaxiDetailPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is TaxiDetailViewModel vm)
        {
            await vm.LoadTaxiCommand.ExecuteAsync(null);
        }
    }
}
