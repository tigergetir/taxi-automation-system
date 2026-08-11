using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Models;
using TaxiManagement.Maui.Services;

namespace TaxiManagement.Maui.ViewModels;

/// <summary>
/// Kullanıcı yönetimi ViewModel.
/// ObservableCollection ile listeleme ve CRUD işlemleri.
/// RadioButton ile rol seçimi yapılır.
/// </summary>
public partial class UserListViewModel : BaseViewModel
{
    private readonly UserApiService _userService;

    [ObservableProperty]
    private ObservableCollection<User> _users = new();

    // Yeni kullanıcı ekleme alanları
    [ObservableProperty]
    private string _newUsername = string.Empty;

    [ObservableProperty]
    private string _newFullName = string.Empty;

    [ObservableProperty]
    private string _newPassword = string.Empty;

    [ObservableProperty]
    private bool _isAdminRole;

    [ObservableProperty]
    private bool _isOperatorRole = true;

    [ObservableProperty]
    private bool _isDriverRole;

    [ObservableProperty]
    private bool _showAddForm;

    // Şoför rolü için şoför seçimi
    [ObservableProperty]
    private ObservableCollection<Driver> _availableDrivers = new();

    [ObservableProperty]
    private Driver? _selectedDriver;

    public UserListViewModel()
    {
        _userService = new UserApiService();
        Title = "Kullanıcı Yönetimi";
    }

    [RelayCommand]
    private async Task LoadUsersAsync()
    {
        IsBusy = true;
        ClearMessage();

        try
        {
            var users = await _userService.GetAllAsync();
            Users.Clear();
            foreach (var user in users)
                Users.Add(user);

            // Şoför listesini de yükle (yeni kullanıcı formundaki picker için)
            var driverService = new DriverApiService();
            var drivers = await driverService.GetAllAsync(isActive: true);
            AvailableDrivers.Clear();
            foreach (var d in drivers)
                AvailableDrivers.Add(d);
        }
        catch (Exception ex)
        {
            ShowMessage($"Kullanıcılar yüklenirken hata: {ex.Message}", true);
        }
        finally
        {
            IsBusy = false;
        }
    }


    [RelayCommand]
    private void ToggleAddForm()
    {
        ShowAddForm = !ShowAddForm;
        if (!ShowAddForm) ClearForm();
    }

    /// <summary>
    /// Yeni kullanıcı ekler. Validation uygulanır.
    /// RadioButton ile seçilen rol atanır.
    /// </summary>
    [RelayCommand]
    private async Task AddUserAsync()
    {
        ClearMessage();

        if (string.IsNullOrWhiteSpace(NewUsername))
        {
            ShowMessage("Kullanıcı adı boş bırakılamaz.", true);
            return;
        }

        if (string.IsNullOrWhiteSpace(NewFullName))
        {
            ShowMessage("Ad Soyad boş bırakılamaz.", true);
            return;
        }

        if (string.IsNullOrWhiteSpace(NewPassword) || NewPassword.Length < 6)
        {
            ShowMessage("Şifre en az 6 karakter olmalıdır.", true);
            return;
        }

        IsBusy = true;

        try
        {
            var dto = new UserDto
            {
                Username = NewUsername.Trim(),
                FullName = NewFullName.Trim(),
                Password = NewPassword,
                Role = IsAdminRole ? "Admin" : IsDriverRole ? "Driver" : "Operator",
                IsActive = true,
                DriverId = IsDriverRole ? SelectedDriver?.Id : null
            };

            var (success, message) = await _userService.CreateAsync(dto);

            if (success)
            {
                await Shell.Current.DisplayAlert("Başarılı", "Kullanıcı başarıyla eklendi.", "Tamam");
                ClearForm();
                ShowAddForm = false;
                await LoadUsersAsync();
            }
            else
            {
                ShowMessage(message, true);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DeleteUserAsync(User user)
    {
        if (user == null) return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Silme Onayı",
            $"{user.FullName} kullanıcısını silmek istediğinize emin misiniz?",
            "Evet", "Hayır");

        if (!confirm) return;

        IsBusy = true;

        try
        {
            var (success, message) = await _userService.DeleteAsync(user.Id);

            if (success)
            {
                Users.Remove(user);
                ShowMessage("Kullanıcı silindi.");
            }
            else
            {
                ShowMessage(message, true);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ClearForm()
    {
        NewUsername = string.Empty;
        NewFullName = string.Empty;
        NewPassword = string.Empty;
        IsAdminRole = false;
        IsOperatorRole = true;
        IsDriverRole = false;
        SelectedDriver = null;
    }
}
