using Microsoft.EntityFrameworkCore;
using OCSTS.Data;

var builder = WebApplication.CreateBuilder(args);

// ==========================================================================
// 1. SERVİSLERİN KAYDEDİLMESİ (DEPENDENCY INJECTION / HİZMET KAYITLARI)
// ==========================================================================
// ASP.NET Core MVC yapısını ve Razor View motorunu projeye dahil ediyoruz.
builder.Services.AddControllersWithViews();

// Entity Framework Core - MSSQL Server ((localdb)\OCSTS -> OCSTS veritabanı) bağlantısı
builder.Services.AddDbContext<OcstsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ==========================================================================
// 2. VERİTABANI OLUŞTURMA VE BAŞLANGIÇ VERİLERİNİN AKTARILMASI
// ==========================================================================
// Uygulama ayağa kalkarken OCSTS veritabanı ve tabloları (Exams, StudyPlans) kontrol edilir.
// Tablolar boşsa mevcut JSON kayıtları tek seferlik MSSQL veritabanına aktarılır.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<OcstsDbContext>();
    DbInitializer.Initialize(dbContext, app.Environment.ContentRootPath);
}

// ==========================================================================
// 3. HTTP İSTEK BORU HATTI (HTTP REQUEST PIPELINE / MIDDLEWARE)
// ==========================================================================
if (!app.Environment.IsDevelopment())
{
    // Sunucu tarafında hata oluştuğunda yönlendirilecek hata sayfası
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// wwwroot klasöründeki statik dosyaların (CSS, JS, resimler) sunulabilmesini sağlar
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// ==========================================================================
// 4. VARSAYILAN ROTA TANIMI (DEFAULT ROUTING)
// ==========================================================================
// Tarayıcıdan adres çubuğuna sadece alan adı girildiğinde (örn: localhost:5000),
// varsayılan olarak HomeController içindeki Index metodunun çalışmasını sağlar.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Uygulamayı başlat ve gelen web isteklerini dinle
app.Run();
