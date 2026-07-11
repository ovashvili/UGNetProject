using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OrdersApi.Configuration;
using OrdersApi.Db;
using OrdersApi.Messaging;
using OrdersApi.Models.Entities;
using OrdersApi.Repositories;
using OrdersApi.Services;
using OrdersApi.Validators;

var builder = WebApplication.CreateBuilder(args);

// Validate Jwt configuration at startup
var jwtSection = builder.Configuration.GetSection("Jwt");
if (!jwtSection.Exists())
{
    throw new InvalidOperationException("Jwt configuration section is missing");
}

var jwtSecretKey = jwtSection["SecretKey"];
if (string.IsNullOrEmpty(jwtSecretKey))
{
    throw new InvalidOperationException("JWT SecretKey is not configured");
}

if (jwtSecretKey.Length < 32)
{
    throw new InvalidOperationException("JWT SecretKey must be at least 32 characters");
}

// Validate DefaultAdmin configuration at startup
var defaultAdminEmail = builder.Configuration["DefaultAdmin:Email"];
var defaultAdminPassword = builder.Configuration["DefaultAdmin:Password"];
if (string.IsNullOrEmpty(defaultAdminEmail) || string.IsNullOrEmpty(defaultAdminPassword))
{
    throw new InvalidOperationException(
        "DefaultAdmin:Email and DefaultAdmin:Password must be configured");
}

builder.Services.AddControllers();

builder.Services.AddRazorPages();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()));

// Register JwtSettings from configuration via IOptions<JwtSettings>
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));

// Add ASP.NET Core Identity with ApplicationUser and AppDbContext
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredLength = 8;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Configure dual authentication: Cookie as default scheme, JWT Bearer for API
builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
        options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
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
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!))
        };
    });

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Add authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("ReaderOrAdmin", policy => policy.RequireRole("Reader", "Admin"));
});

// Register ITokenService as scoped service
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection("RabbitMQ"));

builder.Services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderCommandValidator>();

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

// Apply pending migrations and seed roles/default admin user
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}

await DataSeeder.SeedAsync(app.Services);

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

// Authentication and Authorization middleware in correct order
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapRazorPages();

app.Run();
