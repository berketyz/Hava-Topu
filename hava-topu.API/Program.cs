using hava_topu.API.Data;
using hava_topu.API.Middleware;
using hava_topu.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// --- LOGGING CONFIGURATION ---
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/hava-topu-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// --- 1. SERVİS TANIMLAMALARI ---

// Controller ve JSON Ayarları (Enum'ları isim olarak göstermek için)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Veritabanı Bağlantısı (Senin Connection String ayarın)
if (builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
    {
        options.UseInMemoryDatabase("InMemoryDbForTesting");
        options.ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning));
    });
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
}

// Servisler (Dependency Injection)
builder.Services.AddScoped<BbrScraperService>();
builder.Services.AddScoped<AnalysisService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddHttpClient<IHtmlService, HtmlService>();

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLongForSecurity!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "HavaTopuAPI";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "HavaTopuClient";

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

// *** CORS AYARI (ÇÖZÜM BURADA) ***
// "AllowAll" politikası ile her yerden gelen isteğe izin veriyoruz (Development için)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()  // React localhost:5173 veya 127.0.0.1 fark etmez
              .AllowAnyMethod()  // GET, POST, PUT...
              .AllowAnyHeader(); // Content-Type vs.
    });
});

var app = builder.Build();

// --- 2. MIDDLEWARE SIRALAMASI (ÇOK ÖNEMLİ) ---

// Global Exception Handling (Must be first)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS Yönlendirmesi (Bazen lokalde sertifika sorunu yaratabilir, hata alırsan yorum satırı yap)
app.UseHttpsRedirection();

// *** CORS'U AKTİF ETME (UseRouting'den SONRA, UseAuthorization'dan ÖNCE olmalı) ***
app.UseCors("AllowAll"); 

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

try
{
    Log.Information("Starting Hava Topu API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Expose Program class for Integration Tests
public partial class Program { }