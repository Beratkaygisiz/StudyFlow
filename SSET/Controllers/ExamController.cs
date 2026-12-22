using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OCSTS.Data;
using OCSTS.Models;

namespace OCSTS.Controllers
{
    /// <summary>
    /// MODÜL 01 — SINAV YÖNETİMİ KONTROLCÜSÜ (ExamController):
    /// PostgreSQL (ocsts_db) üzerindeki normalize exams, courses ve students tablolarıyla
    /// sınav CRUD işlemlerini yönetir. Not kaydı işlemini sp_record_exam_score Stored Procedure'ü ile yapar.
    /// </summary>
    public class ExamController : Controller
    {
        private readonly OcstsDbContext _context;

        public ExamController(OcstsDbContext context)
        {
            _context = context;
        }

        private static List<SelectListItem> GetExamTypeItems()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Vize Sınavı", Value = "Vize" },
                new SelectListItem { Text = "Final Sınavı", Value = "Final" },
                new SelectListItem { Text = "Kısa Sınav (Quiz)", Value = "Quiz" },
                new SelectListItem { Text = "Proje / Ödev Teslimi", Value = "Proje / Ödev" }
            };
        }

        private async Task PopulateFormDropdownsAsync()
        {
            ViewBag.ExamTypes = GetExamTypeItems();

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

            ViewBag.ExistingExams = await _context.Exams
                .Include(e => e.Course)
                .AsNoTracking()
                .OrderBy(e => e.ExamDate)
                .ToListAsync();
        }

        // 1. View: Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var exams = await _context.Exams
                .Include(e => e.Course)
                    .ThenInclude(c => c!.Semester)
                .Include(e => e.Student)
                .AsNoTracking()
                .ToListAsync();

            var orderedExams = exams
                .OrderBy(e => e.ExamDate < now)
                .ThenBy(e => e.ExamDate)
                .ToList();

            return View(orderedExams);
        }

        // 2. View: Create [GET]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateFormDropdownsAsync();

            var firstCourseId = await _context.Courses.OrderBy(c => c.Id).Select(c => c.Id).FirstOrDefaultAsync();
            var firstStudentId = await _context.Students.OrderBy(s => s.Id).Select(s => s.Id).FirstOrDefaultAsync();

            var defaultModel = new Exam
            {
                CourseId = firstCourseId,
                StudentId = firstStudentId,
                ExamType = "Vize",
                ExamDate = DateTime.Now.Date.AddDays(7).AddHours(10),
                TargetScore = 90
            };

            return View(defaultModel);
        }

        // 2. Create [POST]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Exam exam)
        {
            if (exam.CourseId <= 0 || exam.StudentId <= 0)
            {
                ModelState.AddModelError("", "Lütfen geçerli bir ders ve öğrenci seçiniz.");
                await PopulateFormDropdownsAsync();
                return View(exam);
            }

            exam.Id = 0;
            exam.ExamType = string.IsNullOrWhiteSpace(exam.ExamType) ? "Vize" : exam.ExamType;
            exam.TargetScore = Math.Clamp(exam.TargetScore, 0, 100);
            exam.Description = string.IsNullOrWhiteSpace(exam.Description) ? null : exam.Description.Trim();

            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();

            var courseName = await _context.Courses
                .Where(c => c.Id == exam.CourseId)
                .Select(c => c.CourseName)
                .FirstOrDefaultAsync() ?? "Seçilen Ders";

            TempData["SuccessMessage"] = $"\"{courseName}\" ({exam.ExamType}) sınavı PostgreSQL veritabanına başarıyla eklendi.";
            return RedirectToAction("Index");
        }

        // 3. Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var examToDelete = await _context.Exams
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (examToDelete != null)
            {
                var name = examToDelete.CourseName;
                _context.Exams.Remove(examToDelete);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"\"{name}\" sınav kaydı veritabanından silindi.";
            }

            return RedirectToAction("Index");
        }

        // 4. Tarihi Geçmiş Sınav İçin Not Girme (PostgreSQL Stored Procedure: sp_record_exam_score)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateScore(int id, int actualScore)
        {
            int clampedScore = Math.Clamp(actualScore, 0, 100);
            string actor = "ocsts_app";

            // PostgreSQL Stored Procedure doğrudan çağrılır (notu kaydeder + audit_logs tablosuna yazar)
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"CALL sp_record_exam_score({id}, {clampedScore}, {actor})");

            var courseName = await _context.Exams
                .Include(e => e.Course)
                .Where(e => e.Id == id)
                .Select(e => e.Course!.CourseName)
                .FirstOrDefaultAsync() ?? "Sınav";

            TempData["SuccessMessage"] = $"\"{courseName}\" notu ({clampedScore}) PostgreSQL sp_record_exam_score saklı yordamı ile kaydedildi ve denetim günlüğüne işlendi.";
            return RedirectToAction("Index");
        }

        // 5. View: Edit [GET]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var exam = await _context.Exams
                .Include(e => e.Course)
                .Include(e => e.Student)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exam == null)
            {
                return RedirectToAction("Index");
            }

            await PopulateFormDropdownsAsync();
            return View(exam);
        }

        // 5. Edit [POST]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Exam exam)
        {
            var existingExam = await _context.Exams.FindAsync(exam.Id);
            if (existingExam == null)
            {
                return RedirectToAction("Index");
            }

            if (exam.CourseId <= 0 || exam.StudentId <= 0)
            {
                ModelState.AddModelError("", "Lütfen geçerli bir ders ve öğrenci seçiniz.");
                await PopulateFormDropdownsAsync();
                return View(exam);
            }

            existingExam.StudentId = exam.StudentId;
            existingExam.CourseId = exam.CourseId;
            existingExam.ExamType = string.IsNullOrWhiteSpace(exam.ExamType) ? "Vize" : exam.ExamType;
            existingExam.ExamDate = exam.ExamDate;
            existingExam.TargetScore = Math.Clamp(exam.TargetScore, 0, 100);
            existingExam.ActualScore = exam.ActualScore.HasValue ? Math.Clamp(exam.ActualScore.Value, 0, 100) : null;
            existingExam.Description = string.IsNullOrWhiteSpace(exam.Description) ? null : exam.Description.Trim();

            await _context.SaveChangesAsync();

            var courseName = await _context.Courses
                .Where(c => c.Id == existingExam.CourseId)
                .Select(c => c.CourseName)
                .FirstOrDefaultAsync() ?? "Sınav";

            TempData["SuccessMessage"] = $"\"{courseName}\" ({existingExam.ExamType}) sınav bilgileri başarıyla güncellendi.";
            return RedirectToAction("Index");
        }
    }
}
