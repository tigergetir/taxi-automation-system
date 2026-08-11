using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TaxiManagement.Api.Endpoints;
using TaxiManagement.Core.Interfaces;
using TaxiManagement.Data;
using TaxiManagement.Data.Services;

var builder = WebApplication.CreateBuilder(args);

// ---- Veritabanı Bağlantısı (EF Core + SQL Server) ----
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---- Dependency Injection: Servis Kayıtları ----
// Interface'ler ve implementasyonları eşleştiriliyor.
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITaxiService, TaxiService>();
builder.Services.AddScoped<IDriverService, DriverService>();
builder.Services.AddScoped<IShiftService, ShiftService>();

// ---- JWT Kimlik Doğrulama ----
var jwtKey = builder.Configuration["Jwt:Key"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// ---- Swagger / OpenAPI ----
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Taksi Yönetim Sistemi API",
        Version = "v1",
        Description = "Taksi Durağı ve Araç/Şoför Yönetim Sistemi Backend API"
    });

    // Swagger'da JWT Bearer token desteği
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Bearer token'ınızı giriniz."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ---- CORS (MAUI istemcisi için) ----
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ---- Middleware Pipeline ----
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Taksi Yönetim API v1");
        c.RoutePrefix = string.Empty; // Swagger ana sayfada açılır
    });
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

// ---- Minimal API Endpoint'lerini Kaydet ----
app.MapAuthEndpoints();
app.MapUserEndpoints();
app.MapTaxiEndpoints();
app.MapDriverEndpoints();
app.MapShiftEndpoints();
app.MapReportEndpoints();

// ---- Veritabanını otomatik oluştur/güncelle (Development) ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();
