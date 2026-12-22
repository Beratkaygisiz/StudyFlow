using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OCSTS.Data;
using OCSTS.Models;

namespace OCSTS.Controllers
{
    /// <summary>
    /// MODÜL 02 — ÇALIŞMA PLANI KONTROLCÜSÜ (StudyPlanController):
    /// PostgreSQL (ocsts_db) üzerindeki study_plans, study_sessions, courses ve students
    /// tablolarını yönetir. Yeni oturum ekleme işlemini sp_log_study_session Stored Procedure'ü ile yapar.
    /// </summary>
    public class StudyPlanController : Controller
    {
        private readonly OcstsDbContext _context;

        public StudyPlanController(OcstsDbContext context)
        {
            _context = context;
        }

        private static List<SelectListItem> GetPriorityItems()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Yüksek Öncelik (Sınava Yakın)", Value = "Yüksek" },
                new SelectListItem { Text = "Orta Öncelik (Haftalık Plan)", Value = "Orta" },
                new SelectListItem { Text = "Düşük Öncelik (Genel Tekrar)", Value = "Düşük" }
            };
        }

        private async Task PopulateFormDropdownsAsync()
        {
            ViewBag.Priorities = GetPriorityItems();

            ViewBag.Courses = await _context.Courses
                .AsNoTracking()
                .OrderBy(c => c.CourseCode)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.CourseCode} — {c.CourseName}"
                })
                .ToListAsync();

            ViewBag.Students = await _context.Students
                .AsNoTracking()
                .OrderBy(s => s.FullName)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.FullName} ({s.Department})"
                })
                .ToListAsync();

            ViewBag.ExistingPlans = await _context.StudyPlans
                .Include(p => p.Course)
                .AsNoTracking()
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }

        // 1. View: Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var plans = await _context.StudyPlans
                .Include(p => p.Course)
                .Include(p => p.Student)
                .Include(p => p.StudySessions)
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .ToListAsync();
            return View(plans);
        }

        // 2. View: Create [GET]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateFormDropdownsAsync();

            var firstCourseId = await _context.Courses.OrderBy(c => c.Id).Select(c => c.Id).FirstOrDefaultAsync();
            var firstStudentId = await _context.Students.OrderBy(s => s.Id).Select(s => s.Id).FirstOrDefaultAsync();

            var defaultModel = new StudyPlan
            {
                CourseId = firstCourseId,
                StudentId = firstStudentId,
                Priority = "Orta",
                PlannedHours = 3,
                CompletedHours = 0,
                IsCompleted = false
            };

            return View(defaultModel);
        }

        // 2. Create [POST]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudyPlan plan)
        {
            if (plan.CourseId <= 0 || plan.StudentId <= 0 || string.IsNullOrWhiteSpace(plan.TopicTitle))
            {
                ModelState.AddModelError("", "Lütfen ders, öğrenci ve çalışılacak konu başlığını giriniz.");
                await PopulateFormDropdownsAsync();
                return View(plan);
            }

            plan.Id = 0;
            plan.TopicTitle = plan.TopicTitle.Trim();
            plan.Priority = string.IsNullOrWhiteSpace(plan.Priority) ? "Orta" : plan.Priority;
            plan.PlannedHours = Math.Max(1, plan.PlannedHours);
            plan.CompletedHours = Math.Max(0, plan.CompletedHours);

            if (plan.IsCompleted && plan.CompletedHours < plan.PlannedHours)
            {
                plan.CompletedHours = plan.PlannedHours;
            }
            plan.IsCompleted = plan.CompletedHours >= plan.PlannedHours;

            _context.StudyPlans.Add(plan);
            await _context.SaveChangesAsync();

            var courseName = await _context.Courses
                .Where(c => c.Id == plan.CourseId)
                .Select(c => c.CourseName)
                .FirstOrDefaultAsync() ?? "Ders";

            TempData["SuccessMessage"] = $"\"{courseName} - {plan.TopicTitle}\" konusu PostgreSQL veritabanına başarıyla eklendi.";
            return RedirectToAction("Index");
        }

        // 3. Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var planToDelete = await _context.StudyPlans.FindAsync(id);
            if (planToDelete != null)
            {
                _context.StudyPlans.Remove(planToDelete);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"\"{planToDelete.TopicTitle}\" konusu (ve bağlı oturumları) veritabanından silindi.";
            }

            return RedirectToAction("Index");
        }

        // 4. Çalışılan Süreyi Doğrudan Güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateHours(int id, int completedHours)
        {
            var plan = await _context.StudyPlans.FindAsync(id);
            if (plan != null)
            {
                plan.CompletedHours = Math.Max(0, completedHours);
                plan.IsCompleted = plan.CompletedHours >= plan.PlannedHours;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"\"{plan.TopicTitle}\" için çalışılan süre {plan.CompletedHours} saat olarak güncellendi.";
            }

            return RedirectToAction("Index");
        }

        // 5. Çalışma Oturumu Ekleme (PostgreSQL Stored Procedure: sp_log_study_session)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogSession(int studyPlanId, int durationHours, string? notes)
        {
            int clampedDuration = Math.Clamp(durationHours, 1, 24);
            string cleanNotes = string.IsNullOrWhiteSpace(notes) ? "" : notes.Trim();
            string actor = "ocsts_app";

            // PostgreSQL Stored Procedure çağrılır:
            // study_sessions tablosuna ekler, study_plans.completed_hours ve is_completed alanlarını günceller, audit_logs yazar
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"CALL sp_log_study_session({studyPlanId}, {clampedDuration}, {cleanNotes}, {actor})");

            var topicTitle = await _context.StudyPlans
                .Where(p => p.Id == studyPlanId)
                .Select(p => p.TopicTitle)
                .FirstOrDefaultAsync() ?? "Konu";

            TempData["SuccessMessage"] = $"\"{topicTitle}\" için +{clampedDuration} saatlik çalışma oturumu sp_log_study_session saklı yordamı ile kaydedildi.";
            return RedirectToAction("Index");
        }

        // 6. View: Edit [GET]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await _context.StudyPlans
                .Include(p => p.Course)
                .Include(p => p.Student)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plan == null)
            {
                return RedirectToAction("Index");
            }

            await PopulateFormDropdownsAsync();
            return View(plan);
        }

        // 6. Edit [POST]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StudyPlan plan)
        {
            var existingPlan = await _context.StudyPlans.FindAsync(plan.Id);
            if (existingPlan == null)
            {
                return RedirectToAction("Index");
            }

            if (plan.CourseId <= 0 || plan.StudentId <= 0 || string.IsNullOrWhiteSpace(plan.TopicTitle))
            {
                ModelState.AddModelError("", "Lütfen ders, öğrenci ve çalışılacak konu başlığını giriniz.");
                await PopulateFormDropdownsAsync();
                return View(plan);
            }

            int plannedHours = Math.Max(1, plan.PlannedHours);
            int completedHours = Math.Max(0, plan.CompletedHours);

            bool newlyMarkedCompleted = !existingPlan.IsCompleted && plan.IsCompleted;
            if (newlyMarkedCompleted && completedHours < plannedHours)
            {
                completedHours = plannedHours;
            }

            existingPlan.StudentId = plan.StudentId;
            existingPlan.CourseId = plan.CourseId;
            existingPlan.TopicTitle = plan.TopicTitle.Trim();
            existingPlan.Priority = string.IsNullOrWhiteSpace(plan.Priority) ? "Orta" : plan.Priority;
            existingPlan.PlannedHours = plannedHours;
            existingPlan.CompletedHours = completedHours;
            existingPlan.IsCompleted = existingPlan.CompletedHours >= existingPlan.PlannedHours;

            await _context.SaveChangesAsync();

            var courseName = await _context.Courses
                .Where(c => c.Id == existingPlan.CourseId)
                .Select(c => c.CourseName)
                .FirstOrDefaultAsync() ?? "Ders";

            TempData["SuccessMessage"] = $"\"{courseName} - {existingPlan.TopicTitle}\" çalışma planı başarıyla güncellendi.";
            return RedirectToAction("Index");
        }
    }
}
