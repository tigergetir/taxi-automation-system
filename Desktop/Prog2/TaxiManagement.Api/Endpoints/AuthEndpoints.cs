using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Interfaces;

namespace TaxiManagement.Api.Endpoints;

/// <summary>
/// Kimlik doğrulama (Auth) endpoint'leri.
/// Login, Logout ve Şifre Değiştirme işlemleri.
/// </summary>
public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        // POST /api/auth/login
        group.MapPost("/login", async (LoginRequest request, IUserService userService, IConfiguration config) =>
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return Results.BadRequest(new { Message = "Kullanıcı adı ve şifre zorunludur." });

            var loginResponse = await userService.LoginAsync(request);
            if (loginResponse == null)
                return Results.Unauthorized();

            // JWT Token oluştur
            var token = GenerateJwtToken(loginResponse, config);
            loginResponse.Token = token;

            return Results.Ok(loginResponse);
        })
        .WithName("Login")
        .AllowAnonymous();

        // POST /api/auth/change-password
        group.MapPost("/change-password", async (ChangePasswordRequest request, IUserService userService, HttpContext httpContext) =>
        {
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Results.Unauthorized();

            if (string.IsNullOrWhiteSpace(request.CurrentPassword) || string.IsNullOrWhiteSpace(request.NewPassword))
                return Results.BadRequest(new { Message = "Mevcut şifre ve yeni şifre zorunludur." });

            if (request.NewPassword != request.ConfirmNewPassword)
                return Results.BadRequest(new { Message = "Yeni şifreler eşleşmiyor." });

            if (request.NewPassword.Length < 6)
                return Results.BadRequest(new { Message = "Yeni şifre en az 6 karakter olmalıdır." });

            var result = await userService.ChangePasswordAsync(userId, request);
            if (!result)
                return Results.BadRequest(new { Message = "Mevcut şifre yanlış veya kullanıcı bulunamadı." });

            return Results.Ok(new { Message = "Şifre başarıyla değiştirildi." });
        })
        .WithName("ChangePassword")
        .RequireAuthorization();

        // POST /api/auth/logout
        group.MapPost("/logout", (HttpContext httpContext) =>
        {
            // JWT stateless olduğu için sunucu tarafında bir işlem gerekmez.
            // İstemci token'ı silecektir.
            return Results.Ok(new { Message = "Başarıyla çıkış yapıldı." });
        })
        .WithName("Logout")
        .RequireAuthorization();
    }

    /// <summary>
    /// JWT token oluşturur.
    /// </summary>
    private static string GenerateJwtToken(LoginResponse user, IConfiguration config)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.GivenName, user.FullName),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
