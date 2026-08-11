using Microsoft.EntityFrameworkCore;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Interfaces;
using TaxiManagement.Core.Models;

namespace TaxiManagement.Data.Services;

/// <summary>
/// Kullanıcı servis implementasyonu.
/// Login, şifre değiştirme ve CRUD operasyonlarını yönetir.
/// BCrypt ile şifre hash'leme yapılır.
/// </summary>
public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Kullanıcı girişi. Username ve şifre doğrulanır.
    /// Başarılı ise kullanıcı bilgileri döner (JWT token API katmanında oluşturulur).
    /// LINQ kullanılarak sorgu yapılır.
    /// </summary>
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .Where(u => u.Username == request.Username && u.IsActive)
            .FirstOrDefaultAsync();

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return null;

        return new LoginResponse
        {
            UserId = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            Role = user.Role,
            DriverId = user.DriverId
        };
    }

    /// <summary>
    /// Şifre değiştirme. Mevcut şifre doğrulanır, sonra yeni şifre BCrypt ile hash'lenir.
    /// </summary>
    public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordRequest request)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
            return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.ModifiedBy = user.Username;
        user.ModifiedDate = DateTime.Now;

        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Tüm kullanıcıları LINQ ile sorgulayarak listeler.
    /// </summary>
    public async Task<List<User>> GetAllAsync()
    {
        return await _context.Users
            .OrderBy(u => u.FullName)
            .ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    /// <summary>
    /// Yeni kullanıcı oluşturur. Şifre BCrypt ile hash'lenir.
    /// Audit alanları (CreatedBy, CreatedDate) set edilir.
    /// </summary>
    public async Task<User> CreateAsync(UserDto dto, string currentUser)
    {
        var user = new User
        {
            Username = dto.Username,
            FullName = dto.FullName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role,
            IsActive = dto.IsActive,
            DriverId = dto.DriverId,
            CreatedBy = currentUser,
            CreatedDate = DateTime.Now
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    /// <summary>
    /// Kullanıcı günceller. Audit alanları (ModifiedBy, ModifiedDate) set edilir.
    /// </summary>
    public async Task<User?> UpdateAsync(int id, UserUpdateDto dto, string currentUser)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;

        user.FullName = dto.FullName;
        user.Role = dto.Role;
        user.IsActive = dto.IsActive;
        user.DriverId = dto.DriverId;
        user.ModifiedBy = currentUser;
        user.ModifiedDate = DateTime.Now;

        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
}
