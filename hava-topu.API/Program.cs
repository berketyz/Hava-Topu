using hava_topu.API.Data;
using hava_topu.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- 1. SERVİS TANIMLARI ---

// Veritabanı Bağlantısı
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Controller ve Swagger destekleri
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Scraper Servisini ve HttpClient desteğini ekliyoruz
// (Bu satır servisi sisteme tanıtmaya yeterlidir)
builder.Services.AddHttpClient<BbrScraperService>();

builder.Services.AddScoped<AnalysisService>();

// --- 2. UYGULAMAYI İNŞA ETME ---
var app = builder.Build();

// --- 3. HTTP İSTEK HATTI (Pipeline) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();