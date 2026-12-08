using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OCSTS.Data;
using OCSTS.Models;

namespace OCSTS.ViewComponents
{
    /// <summary>
    /// ============================================================================
    /// [KISIM 2 İSTERİ] - VIEWCOMPONENT TANIMI (AcademicSummaryViewComponent)
    /// ============================================================================
    /// ViewComponent Nedir ve Neden Kullanılır?
    /// - PartialView'dan farklı olarak kendi bağımsız C# iş mantığına (InvokeAsync metodu) sahiptir.
    /// - Ana sayfanın Controller'ına ekstra kod yüklemeden, Entity Framework Core (OcstsDbContext)
    ///   aracılığıyla MSSQL (OCSTS) veritabanındaki Exams ve StudyPlans tablolarından
    ///   canlı istatistiksel özet hesaplar ve kendi görünümünü (Default.cshtml) üretir.
    ///
    /// Hangi Sayfalarda Gösterilmektedir? (Farklı Sayfalarda Uygun Senaryo):
    /// 1. Home/Index.cshtml      -> mode = "full"    (Tüm akademik özet kartları ve genel ilerleme)
    /// 2. Exam/Index.cshtml      -> mode = "exams"   (Sadece sınav odaklı KPI özet şeridi)
    /// 3. StudyPlan/Index.cshtml -> mode = "study"   (Sadece çalışma planı ve saat ilerleme özeti)
    /// 4. Home/About.cshtml      -> mode = "compact" (Hakkında sayfasında canlı sistem durum özeti)
    /// ============================================================================
    /// </summary>
    public class AcademicSummaryViewComponent : ViewComponent
    {
        private readonly OcstsDbContext _context;

        public AcademicSummaryViewComponent(OcstsDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(string mode = "full")
        {
            // 1. MSSQL (OCSTS) veritabanından güncel sınav ve çalışma planı kayıtlarını al
            var exams = await _context.Exams.AsNoTracking().ToListAsync();
            var plans = await _context.StudyPlans.AsNoTracking().ToListAsync();
            var now = DateTime.Now;

            // 2. Sınav istatistiklerini hesapla
            var upcomingExams = exams
                .Where(e => e.ExamDate >= now)
                .OrderBy(e => e.ExamDate)
                .ToList();

            var scoredExams = exams
                .Where(e => e.ActualScore.HasValue)
                .ToList();

            var pendingScoreExams = exams
                .Count(e => e.ExamDate < now && !e.ActualScore.HasValue);

            // 3. Çalışma planı ilerleme yüzdesini hesapla
            int totalPlannedHours = plans.Sum(p => p.PlannedHours);
            int totalCompletedHours = plans.Sum(p => p.CompletedHours);
            int completionPercentage = totalPlannedHours > 0
                ? Math.Min(100, (int)Math.Round((double)totalCompletedHours / totalPlannedHours * 100))
                : 0;

            // 4. Hesaplanan verileri ViewModel içerisine doldur
            var summaryModel = new AcademicSummaryViewModel
            {
                Mode = mode,
                TotalExams = exams.Count,
                UpcomingExamsCount = upcomingExams.Count,
                PendingScoreExamsCount = pendingScoreExams,
                AverageTargetScore = exams.Count > 0 ? Math.Round(exams.Average(e => e.TargetScore), 1) : 0,
                AverageActualScore = scoredExams.Count > 0 ? Math.Round(scoredExams.Average(e => e.ActualScore!.Value), 1) : null,
                NextUpcomingExam = upcomingExams.FirstOrDefault(),

                TotalTopics = plans.Count,
                CompletedTopics = plans.Count(p => p.IsCompleted || (p.PlannedHours > 0 && p.CompletedHours >= p.PlannedHours)),
                TotalPlannedHours = totalPlannedHours,
                TotalCompletedHours = totalCompletedHours,
                CompletionPercentage = completionPercentage
            };

            // Views/Shared/Components/AcademicSummary/Default.cshtml dosyasını render eder
            return View(summaryModel);
        }
    }
}
