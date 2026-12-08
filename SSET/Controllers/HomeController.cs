using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OCSTS.Data;
using OCSTS.Models;

namespace OCSTS.Controllers
{
    /// <summary>
    /// ANA KONTROLCÜ (HomeController):
    /// Karşılama ekranı (Index) ve Proje Hakkında (About) sayfalarını yönetir.
    /// Sınav ve çalışma planı verilerini Entity Framework Core (OcstsDbContext) üzerinden
    /// doğrudan MSSQL (OCSTS) veritabanından okuyarak DashboardViewModel ile Ana Sayfaya taşır.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly OcstsDbContext _context;

        public HomeController(OcstsDbContext context)
        {
            _context = context;
        }

        // 1. View: Index (Karşılama Ekranı ve Genel Akademik Gösterge Paneli)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;

            var exams = await _context.Exams
                .AsNoTracking()
                .ToListAsync();

            var plans = await _context.StudyPlans
                .AsNoTracking()
                .ToListAsync();

            var dashboardModel = new DashboardViewModel
            {
                UpcomingAndRecentExams = exams
                    .OrderBy(e => e.ExamDate < now) // Önce yaklaşan sınavlar, sonra geçmiş sınavlar
                    .ThenBy(e => e.ExamDate)
                    .ToList(),
                StudyPlans = plans
                    .OrderBy(p => p.IsCompleted || (p.PlannedHours > 0 && p.CompletedHours >= p.PlannedHours)) // Önce devam eden konular
                    .ThenByDescending(p => p.Id)
                    .ToList()
            };

            return View(dashboardModel);
        }

        // 2. View: About (Proje Vizyonu, Modüller ve MSSQL + EF Core Teknik Mimarisi)
        [HttpGet]
        public IActionResult About()
        {
            ViewBag.ProjectName = "OCSTS — Öğrenci Çalışma ve Sınav Takip Sistemi";
            ViewBag.Subtitle = "Tek bir yerden planla, takip et, düzenle.";
            return View();
        }

        // Hata Sayfası
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
