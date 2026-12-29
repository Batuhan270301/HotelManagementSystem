using Microsoft.EntityFrameworkCore;
using HotelManagement.API.Data;
using HotelManagement.API.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using HotelManagement.API.Repositories;
using HotelManagement.API.Services;
using FluentValidation;
using HotelManagement.API.Validators;
using HotelManagement.API.Middleware;
using Serilog;
using Scalar.AspNetCore;
using HotelManagement.API.Hubs;

var builder = WebApplication.CreateBuilder(args);
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .CreateLogger();


builder.Host.UseSerilog();

var jwtKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrEmpty(jwtKey))
{
    throw new Exception("JWT anahtarı yapılandırılmamış!");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey))
        };

        // SignalR bağlantılarında URL üzerinden gelen JWT token'ını oku
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];

                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) &&
                    path.StartsWithSegments("/requestHub"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });


builder.Services.AddAuthorization();

// Repository ve Service kayıtları
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(EfGenericRepository<>));

builder.Services.AddScoped<RequestService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});
builder.Services.AddSignalR();
builder.Services.AddOpenApi();
builder.Services.AddValidatorsFromAssemblyContaining<CreateRequestValidator>();

var app = builder.Build();

// Veritabanı tablolarını oluştur
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseMiddleware<RequestTimingMiddleware>();

// İlk personel hesabını oluştur
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!await context.Staffs.AnyAsync())
    {
        var staff = new Staff
        {
            FullName = "Otel Personeli",
            Username = "personel"
        };

        var passwordService = new PasswordService();

        staff.PasswordHash = passwordService.HashPassword(
            "Staff12345"
        );

        context.Staffs.Add(staff);

        await context.SaveChangesAsync();
    }
}

app.UseCors("ReactPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<RequestHub>("/requestHub");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}


// Misafirin kendi profilini görüntüleme
app.MapGet("/api/guests/me", async (
    HttpContext httpContext,
    AppDbContext context) =>
{
    var guestId = httpContext.User.FindFirst(
        ClaimTypes.NameIdentifier)?.Value;

    if (guestId == null)
    {
        return Results.Unauthorized();
    }

    var guest = await context.Guests.FindAsync(int.Parse(guestId));

    if (guest == null)
    {
        return Results.NotFound("Misafir bulunamadı.");
    }

    return Results.Ok(new
    {
        guest.Id,
        guest.FullName,
        guest.RoomNumber,
        guest.Username
    });
})
.RequireAuthorization(policy => policy.RequireRole("Guest"));

// Misafirin kendi taleplerini listeleme
app.MapGet("/api/guests/me/requests", async (
    HttpContext httpContext,
    AppDbContext context) =>
{
    var guestId = httpContext.User.FindFirst(
        ClaimTypes.NameIdentifier)?.Value;

    if (guestId == null)
    {
        return Results.Unauthorized();
    }

    var requests = await context.Requests
        .Where(r => r.GuestId == int.Parse(guestId))
        .ToListAsync();

    return Results.Ok(requests);
})
.RequireAuthorization();

app.Run();
