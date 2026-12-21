using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using OCSTS.Data;
using OCSTS.Models;

namespace OCSTS.Controllers
{
    /// <summary>
    /// MODÜL 03 — DERS VE DÖNEM YÖNETİMİ (CourseController):
    /// 3NF normalize courses ve semesters tablolarını yönetir.
    /// UNIQUE (semester_id, course_code), CHECK (credits) ve FOREIGN KEY (ON DELETE RESTRICT)
    /// kısıtlarını canlı olarak uygular.
    /// </summary>
    public class CourseController : Controller
    {
        private readonly OcstsDbContext _context;

        public CourseController(OcstsDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses
                .Include(c => c.Semester)
                .Include(c => c.Exams)
                .Include(c => c.StudyPlans)
                .AsNoTracking()
                .OrderBy(c => c.CourseCode)
                .ToListAsync();

            ViewBag.Semesters = await _context.Semesters
                .AsNoTracking()
                .OrderByDescending(s => s.IsActive)
                .ThenBy(s => s.StartDate)
                .ToListAsync();

            return View(courses);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateSemestersAsync();

            var activeSemesterId = await _context.Semesters
                .OrderByDescending(s => s.IsActive)
                .Select(s => s.Id)
                .FirstOrDefaultAsync();

            return View(new Course
            {
                SemesterId = activeSemesterId,
                Credits = 4
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course)
        {
            if (string.IsNullOrWhiteSpace(course.CourseCode) || string.IsNullOrWhiteSpace(course.CourseName))
            {
                ModelState.AddModelError("", "Lütfen ders kodu ve ders adını giriniz.");
                await PopulateSemestersAsync();
                return View(course);
            }

            course.Id = 0;
            course.CourseCode = course.CourseCode.Trim().ToUpperInvariant();
            course.CourseName = course.CourseName.Trim();
            course.InstructorName = string.IsNullOrWhiteSpace(course.InstructorName) ? "Dr. Öğr. Üyesi" : course.InstructorName.Trim();
            course.Credits = Math.Clamp(course.Credits, 1, 15);

            try
            {
                _context.Courses.Add(course);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"\"{course.CourseCode} — {course.CourseName}\" dersi PostgreSQL courses tablosuna eklendi.";
                return RedirectToAction("Index");
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg && pg.SqlState == "23505")
            {
                ModelState.AddModelError("", $"Bu dönemde \"{course.CourseCode}\" kodlu bir ders zaten kayıtlı (UNIQUE kısıtı: uq_courses_semester_code).");
                await PopulateSemestersAsync();
                return View(course);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return RedirectToAction("Index");
            }

            try
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"\"{course.CourseCode} — {course.CourseName}\" dersi silindi.";
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg && pg.SqlState == "23503")
            {
                // Foreign Key (ON DELETE RESTRICT) veri bütünlüğü koruması
                TempData["ErrorMessage"] = $"\"{course.CourseName}\" dersi silinemedi! Bu derse bağlı sınav veya çalışma planı kayıtları bulunduğundan PostgreSQL FOREIGN KEY (ON DELETE RESTRICT) kısıtı veri bütünlüğünü korudu.";
            }

            return RedirectToAction("Index");
        }

        private async Task PopulateSemestersAsync()
        {
            ViewBag.Semesters = await _context.Semesters
                .AsNoTracking()
                .OrderByDescending(s => s.IsActive)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.IsActive ? $"{s.Name} (Aktif)" : s.Name
                })
                .ToListAsync();
        }
    }
}
