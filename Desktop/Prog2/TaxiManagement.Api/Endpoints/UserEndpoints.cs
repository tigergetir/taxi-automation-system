using System.Security.Claims;
using TaxiManagement.Core.DTOs;
using TaxiManagement.Core.Interfaces;

namespace TaxiManagement.Api.Endpoints;

/// <summary>
/// Kullanıcı yönetimi CRUD endpoint'leri.
/// </summary>
public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users").WithTags("Users").RequireAuthorization();

        // GET /api/users
        group.MapGet("/", async (IUserService userService) =>
        {
            var users = await userService.GetAllAsync();
            return Results.Ok(users.Select(u => new
            {
                u.Id,
                u.Username,
                u.FullName,
                u.Role,
                u.IsActive,
                u.CreatedBy,
                u.CreatedDate,
                u.ModifiedBy,
                u.ModifiedDate
            }));
        })
        .WithName("GetAllUsers");

        // GET /api/users/{id}
        group.MapGet("/{id:int}", async (int id, IUserService userService) =>
        {
            var user = await userService.GetByIdAsync(id);
            if (user == null) return Results.NotFound(new { Message = "Kullanıcı bulunamadı." });

            return Results.Ok(new
            {
                user.Id,
                user.Username,
                user.FullName,
                user.Role,
                user.IsActive,
                user.CreatedBy,
                user.CreatedDate,
                user.ModifiedBy,
                user.ModifiedDate
            });
        })
        .WithName("GetUserById");

        // POST /api/users
        group.MapPost("/", async (UserDto dto, IUserService userService, HttpContext httpContext) =>
        {
            var currentUser = httpContext.User.FindFirst(ClaimTypes.Name)?.Value ?? "System";

            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Password))
                return Results.BadRequest(new { Message = "Kullanıcı adı, ad soyad ve şifre zorunludur." });

            try
            {
                var user = await userService.CreateAsync(dto, currentUser);
                return Results.Created($"/api/users/{user.Id}", new { user.Id, user.Username, user.FullName, user.Role });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { Message = $"Kullanıcı oluşturulamadı: {ex.Message}" });
            }
        })
        .WithName("CreateUser");

        // PUT /api/users/{id}
        group.MapPut("/{id:int}", async (int id, UserUpdateDto dto, IUserService userService, HttpContext httpContext) =>
        {
            var currentUser = httpContext.User.FindFirst(ClaimTypes.Name)?.Value ?? "System";

            if (string.IsNullOrWhiteSpace(dto.FullName))
                return Results.BadRequest(new { Message = "Ad Soyad zorunludur." });

            var user = await userService.UpdateAsync(id, dto, currentUser);
            if (user == null) return Results.NotFound(new { Message = "Kullanıcı bulunamadı." });

            return Results.Ok(new { user.Id, user.Username, user.FullName, user.Role, user.IsActive });
        })
        .WithName("UpdateUser");

        // DELETE /api/users/{id}
        group.MapDelete("/{id:int}", async (int id, IUserService userService) =>
        {
            var result = await userService.DeleteAsync(id);
            if (!result) return Results.NotFound(new { Message = "Kullanıcı bulunamadı." });

            return Results.Ok(new { Message = "Kullanıcı başarıyla silindi." });
        })
        .WithName("DeleteUser");
    }
}
