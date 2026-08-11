using TaxiManagement.Maui.Views;

namespace TaxiManagement.Maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Rota Kayıtları — Detail ve Diğer Sayfalar için
        Routing.RegisterRoute("taxidetail", typeof(TaxiDetailPage));
        Routing.RegisterRoute("driverdetail", typeof(DriverDetailPage));
        Routing.RegisterRoute("shiftdetail", typeof(ShiftDetailPage));
        Routing.RegisterRoute("changepassword", typeof(ChangePasswordPage));
        Routing.RegisterRoute("addtaxi", typeof(AddTaxiPage));
        Routing.RegisterRoute("adddriver", typeof(AddDriverPage));
    }
}
