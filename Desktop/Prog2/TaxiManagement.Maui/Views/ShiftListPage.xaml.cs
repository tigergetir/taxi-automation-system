using TaxiManagement.Maui.ViewModels;

namespace TaxiManagement.Maui.Views;

public partial class ShiftListPage : ContentPage
{
    public ShiftListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ShiftListViewModel vm)
        {
            await vm.LoadPickerDataCommand.ExecuteAsync(null);
            await vm.LoadShiftsCommand.ExecuteAsync(null);
        }
    }
}
