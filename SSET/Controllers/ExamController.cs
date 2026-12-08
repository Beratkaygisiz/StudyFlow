using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OCSTS.Data;
using OCSTS.Models;

namespace OCSTS.Controllers
{
    /// <summary>
    /// MODÜL 01 — SINAV YÖNETİMİ KONTROLCÜSÜ (ExamController):
    /// MSSQL (OCSTS) veritabanındaki Exams tablosu üzerinde sınavları listeleme,
    /// HtmlHelpers formu ile yeni sınav ekleme, güncelleme, geçmiş sınavlara not girme
    /// ve silme (CRUD) işlemlerini Entity Framework Core ile yönetir.
    /// </summary>
    public class ExamController : Controller
    {
        private readonly OcstsDbContext _context;

        public ExamController(OcstsDbContext context)
        {
            _context = context;
        }

        // Html.DropDownListFor için sınav türü seçeneklerini hazırlar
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

        // 1. View: Index (Sınavların Listelendiği Sayfa)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var exams = await _context.Exams
                .AsNoTracking()
                .ToListAsync();

            var orderedExams = exams
                .OrderBy(e => e.ExamDate < now)
                .ThenBy(e => e.ExamDate)
                .ToList();

            return View(orderedExams);
        }

        // 2. View: Create [GET] (HtmlHelpers ile Yeni Sınav Ekleme Formunu Açar)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.ExamTypes = GetExamTypeItems();
            // Sağ panelde _ExamCardPartial ile mevcut sınavları önizlemek için gönderilir
            ViewBag.ExistingExams = await _context.Exams
                .AsNoTracking()
                .OrderBy(e => e.ExamDate)
                .ToListAsync();

            var defaultModel = new Exam
            {
                ExamType = "Vize",
                ExamDate = DateTime.Now.Date.AddDays(7).AddHours(10),
                TargetScore = 90
            };

            return View(defaultModel);
        }

        // 2. Create [POST] (Formdan HtmlHelpers ile Gönderilen Veriyi MSSQL Exams Tablosuna Kaydeder)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Exam exam)
        {
            if (string.IsNullOrWhiteSpace(exam.CourseName))
            {
                ModelState.AddModelError(nameof(Exam.CourseName), "Lütfen ders adını giriniz.");
                ViewBag.ExamTypes = GetExamTypeItems();
                ViewBag.ExistingExams = await _context.Exams
                    .AsNoTracking()
                    .OrderBy(e => e.ExamDate)
                    .ToListAsync();
                return View(exam);
            }

            exam.Id = 0; // IDENTITY(1,1) tarafından otomatik atanır
            exam.CourseName = exam.CourseName.Trim();
            exam.ExamType = string.IsNullOrWhiteSpace(exam.ExamType) ? "Vize" : exam.ExamType;
            exam.TargetScore = Math.Clamp(exam.TargetScore, 0, 100);
            exam.Description = string.IsNullOrWhiteSpace(exam.Description) ? null : exam.Description.Trim();

            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();

            // Diğer sayfada (_AlertMessagePartial ile) gösterilecek başarı mesajı
            TempData["SuccessMessage"] = $"\"{exam.CourseName}\" ({exam.ExamType}) sınavı MSSQL veritabanına başarıyla eklendi.";

            return RedirectToAction("Index");
        }

        // 3. Sınav Silme İşlemi
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var examToDelete = await _context.Exams.FindAsync(id);
            if (examToDelete != null)
            {
                _context.Exams.Remove(examToDelete);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"\"{examToDelete.CourseName}\" sınav kaydı veritabanından silindi.";
            }

            return RedirectToAction("Index");
        }

        // 4. Tarihi Geçmiş Sınav İçin Not Girme İşlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateScore(int id, int actualScore)
        {
            var exam = await _context.Exams.FindAsync(id);
            if (exam != null)
            {
                exam.ActualScore = Math.Clamp(actualScore, 0, 100);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"\"{exam.CourseName}\" sınavı için alınan not ({exam.ActualScore}) kaydedildi.";
            }

            return RedirectToAction("Index");
        }

        // 5. View: Edit [GET] (Mevcut Sınavı Güncelleme Formunu Açar)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var exam = await _context.Exams.FindAsync(id);
            if (exam == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.ExamTypes = GetExamTypeItems();
            ViewBag.ExistingExams = await _context.Exams
                .AsNoTracking()
                .OrderBy(e => e.ExamDate)
                .ToListAsync();
            return View(exam);
        }

        // 5. Edit [POST] (Güncellenen Sınav Bilgilerini MSSQL Veritabanına Kaydeder)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Exam exam)
        {
            var existingExam = await _context.Exams.FindAsync(exam.Id);
            if (existingExam == null)
            {
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(exam.CourseName))
            {
                ModelState.AddModelError(nameof(Exam.CourseName), "Lütfen ders adını giriniz.");
                ViewBag.ExamTypes = GetExamTypeItems();
                ViewBag.ExistingExams = await _context.Exams
                    .AsNoTracking()
                    .OrderBy(e => e.ExamDate)
                    .ToListAsync();
                return View(exam);
            }

            existingExam.CourseName = exam.CourseName.Trim();
            existingExam.ExamType = string.IsNullOrWhiteSpace(exam.ExamType) ? "Vize" : exam.ExamType;
            existingExam.ExamDate = exam.ExamDate;
            existingExam.TargetScore = Math.Clamp(exam.TargetScore, 0, 100);
            existingExam.ActualScore = exam.ActualScore.HasValue ? Math.Clamp(exam.ActualScore.Value, 0, 100) : null;
            existingExam.Description = string.IsNullOrWhiteSpace(exam.Description) ? null : exam.Description.Trim();

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"\"{existingExam.CourseName}\" ({existingExam.ExamType}) sınav bilgileri başarıyla güncellendi.";
            return RedirectToAction("Index");
        }
    }
}
