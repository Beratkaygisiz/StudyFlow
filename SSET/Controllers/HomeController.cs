using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OCSTS.Data;
using OCSTS.Models;

namespace OCSTS.Controllers
{
    /// <summary>
    /// ANA KONTROLCÜ (HomeController):
    /// Karşılama ekranı (Index) ve Proje Hakkında (About) sayfalarını yönetir.
    /// 3NF normalize PostgreSQL tablolarından (exams, study_plans, courses, students)
    /// ilişkili verileri okuyarak DashboardViewModel ile Ana Sayfaya taşır.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly OcstsDbContext _context;

        public HomeController(OcstsDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;

            var exams = await _context.Exams
                .Include(e => e.Course)
                .Include(e => e.Student)
                .AsNoTracking()
                .ToListAsync();

            var plans = await _context.StudyPlans
                .Include(p => p.Course)
                .Include(p => p.Student)
                .AsNoTracking()
                .ToListAsync();

            var dashboardModel = new DashboardViewModel
            {
                UpcomingAndRecentExams = exams
                    .OrderBy(e => e.ExamDate < now)
                    .ThenBy(e => e.ExamDate)
                    .ToList(),
                StudyPlans = plans
                    .OrderBy(p => p.IsCompleted || (p.PlannedHours > 0 && p.CompletedHours >= p.PlannedHours))
                    .ThenByDescending(p => p.Id)
                    .ToList()
            };

            return View(dashboardModel);
        }

        [HttpGet]
        public IActionResult About()
        {
            ViewBag.ProjectName = "OCSTS — Öğrenci Çalışma ve Sınav Takip Sistemi";
            ViewBag.Subtitle = "Tek bir yerden planla, takip et, düzenle.";
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
