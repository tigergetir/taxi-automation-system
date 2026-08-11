using TaxiManagement.Maui.ViewModels;

namespace TaxiManagement.Maui.Views;

public partial class UserListPage : ContentPage
{
    public UserListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is UserListViewModel vm)
            await vm.LoadUsersCommand.ExecuteAsync(null);
    }
}
