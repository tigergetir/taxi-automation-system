using TaxiManagement.Maui.ViewModels;

namespace TaxiManagement.Maui.Views;

public partial class ShiftDetailPage : ContentPage
{
    public ShiftDetailPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ShiftDetailViewModel vm)
        {
            await vm.LoadPickerDataCommand.ExecuteAsync(null);
            await vm.LoadShiftCommand.ExecuteAsync(null);
        }
    }
}
