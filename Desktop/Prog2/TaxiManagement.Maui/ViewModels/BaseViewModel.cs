using CommunityToolkit.Mvvm.ComponentModel;

namespace TaxiManagement.Maui.ViewModels;

/// <summary>
/// Tüm ViewModel'ların miras aldığı temel sınıf.
/// MVVM pattern — INotifyPropertyChanged otomatik olarak CommunityToolkit ile sağlanır.
/// OOP — Inheritance prensibi uygulanır.
/// </summary>
public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    /// <summary>
    /// Kullanıcıya bilgilendirme mesajı gösterir.
    /// </summary>
    protected void ShowMessage(string message, bool isError = false)
    {
        StatusMessage = message;
        HasError = isError;
    }

    /// <summary>
    /// Mesajı temizler.
    /// </summary>
    protected void ClearMessage()
    {
        StatusMessage = string.Empty;
        HasError = false;
    }
}
