using Microsoft.EntityFrameworkCore;
using OCSTS.Data;

// PostgreSQL "timestamp without time zone" sütunlarıyla yerel DateTime değerlerinin sorunsuz çalışması için
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// ==========================================================================
// 1. SERVİSLERİN KAYDEDİLMESİ (DEPENDENCY INJECTION / HİZMET KAYITLARI)
// ==========================================================================
builder.Services.AddControllersWithViews();

// Entity Framework Core - PostgreSQL 19 (ocsts_db / en az yetkili rol: ocsts_app)
builder.Services.AddDbContext<OcstsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ==========================================================================
// 2. HTTP İSTEK BORU HATTI (HTTP REQUEST PIPELINE / MIDDLEWARE)
// ==========================================================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

// ==========================================================================
// 3. VARSAYILAN ROTA TANIMI (DEFAULT ROUTING)
// ==========================================================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
