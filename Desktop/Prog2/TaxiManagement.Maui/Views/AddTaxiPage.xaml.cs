namespace TaxiManagement.Maui.Views;

public partial class AddTaxiPage : ContentPage
{
    public AddTaxiPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ViewModels.AddTaxiViewModel vm)
        {
            vm.LoadDriversCommand.Execute(null);
        }
    }
}
