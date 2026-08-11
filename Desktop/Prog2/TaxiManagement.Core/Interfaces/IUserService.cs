using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Models;

namespace TaxiManagement.Core.Interfaces;

/// <summary>
/// Kullanıcı işlemleri için servis arayüzü.
/// Login, Logout, Şifre Değiştirme ve CRUD operasyonları.
/// OOP - Polymorphism prensibi (Interface üzerinden).
/// </summary>
public interface IUserService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<bool> ChangePasswordAsync(int userId, ChangePasswordRequest request);
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User> CreateAsync(UserDto dto, string currentUser);
    Task<User?> UpdateAsync(int id, UserUpdateDto dto, string currentUser);
    Task<bool> DeleteAsync(int id);
}
