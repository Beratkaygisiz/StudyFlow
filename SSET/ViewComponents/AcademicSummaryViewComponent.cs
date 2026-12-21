using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OCSTS.Data;
using OCSTS.Models;

namespace OCSTS.ViewComponents
{
    /// <summary>
    /// [KISIM 2 İSTERİ] - VIEWCOMPONENT TANIMI (AcademicSummaryViewComponent)
    /// PostgreSQL (ocsts_db) üzerindeki normalize exams, courses ve study_plans tablolarından
    /// canlı akademik istatistik özetini hesaplar ve 4 farklı sayfada (full/exams/study/compact) gösterir.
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
            var exams = await _context.Exams
                .Include(e => e.Course)
                .AsNoTracking()
                .ToListAsync();

            var plans = await _context.StudyPlans
                .Include(p => p.Course)
                .AsNoTracking()
                .ToListAsync();

            var now = DateTime.Now;

            var upcomingExams = exams
                .Where(e => e.ExamDate >= now)
                .OrderBy(e => e.ExamDate)
                .ToList();

            var scoredExams = exams
                .Where(e => e.ActualScore.HasValue)
                .ToList();

            var pendingScoreExams = exams
                .Count(e => e.ExamDate < now && !e.ActualScore.HasValue);

            int totalPlannedHours = plans.Sum(p => p.PlannedHours);
            int totalCompletedHours = plans.Sum(p => p.CompletedHours);
            int completionPercentage = totalPlannedHours > 0
                ? Math.Min(100, (int)Math.Round((double)totalCompletedHours / totalPlannedHours * 100))
                : 0;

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

            return View(summaryModel);
        }
    }
}
