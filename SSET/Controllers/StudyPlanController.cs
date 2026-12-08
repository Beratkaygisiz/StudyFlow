using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OCSTS.Data;
using OCSTS.Models;

namespace OCSTS.Controllers
{
    /// <summary>
    /// MODÜL 02 — ÇALIŞMA PLANI KONTROLCÜSÜ (StudyPlanController):
    /// MSSQL (OCSTS) veritabanındaki StudyPlans tablosu üzerinde ders konularını listeleme,
    /// HtmlHelpers formu ile yeni konu ekleme, mevcut konuları güncelleme, çalışılan süreyi
    /// takip etme ve silme (CRUD) işlemlerini Entity Framework Core ile yönetir.
    /// </summary>
    public class StudyPlanController : Controller
    {
        private readonly OcstsDbContext _context;

        public StudyPlanController(OcstsDbContext context)
        {
            _context = context;
        }

        // Html.DropDownListFor için öncelik seçeneklerini hazırlar
        private static List<SelectListItem> GetPriorityItems()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Yüksek Öncelik (Sınava Yakın)", Value = "Yüksek" },
                new SelectListItem { Text = "Orta Öncelik (Haftalık Plan)", Value = "Orta" },
                new SelectListItem { Text = "Düşük Öncelik (Genel Tekrar)", Value = "Düşük" }
            };
        }

        // 1. View: Index (Çalışma Konularının Listelendiği Sayfa)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var plans = await _context.StudyPlans
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .ToListAsync();
            return View(plans);
        }

        // 2. View: Create [GET] (HtmlHelpers ile Yeni Konu Ekleme Formunu Açar)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Priorities = GetPriorityItems();
            // Sağ panelde _StudyPlanCardPartial ile mevcut çalışma konularını önizlemek için gönderilir
            ViewBag.ExistingPlans = await _context.StudyPlans
                .AsNoTracking()
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            var defaultModel = new StudyPlan
            {
                Priority = "Orta",
                PlannedHours = 3,
                CompletedHours = 0,
                IsCompleted = false
            };

            return View(defaultModel);
        }

        // 2. Create [POST] (Formdan HtmlHelpers ile Gönderilen Konuyu MSSQL StudyPlans Tablosuna Kaydeder)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudyPlan plan)
        {
            if (string.IsNullOrWhiteSpace(plan.CourseName) || string.IsNullOrWhiteSpace(plan.TopicTitle))
            {
                ModelState.AddModelError("", "Lütfen ders adını ve çalışılacak konu başlığını giriniz.");
                ViewBag.Priorities = GetPriorityItems();
                ViewBag.ExistingPlans = await _context.StudyPlans
                    .AsNoTracking()
                    .OrderByDescending(p => p.Id)
                    .ToListAsync();
                return View(plan);
            }

            plan.Id = 0; // IDENTITY(1,1) tarafından otomatik atanır
            plan.CourseName = plan.CourseName.Trim();
            plan.TopicTitle = plan.TopicTitle.Trim();
            plan.Priority = string.IsNullOrWhiteSpace(plan.Priority) ? "Orta" : plan.Priority;
            plan.PlannedHours = Math.Max(1, plan.PlannedHours);
            plan.CompletedHours = Math.Max(0, plan.CompletedHours);

            // Eğer kullanıcı "Tamamlandı" kutusunu işaretlediyse veya çalışılan süre hedefe ulaştıysa tamamlandı yap
            if (plan.IsCompleted && plan.CompletedHours < plan.PlannedHours)
            {
                plan.CompletedHours = plan.PlannedHours;
            }
            plan.IsCompleted = plan.CompletedHours >= plan.PlannedHours;

            _context.StudyPlans.Add(plan);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"\"{plan.CourseName} - {plan.TopicTitle}\" konusu MSSQL veritabanına başarıyla eklendi.";

            return RedirectToAction("Index");
        }

        // 3. Çalışma Konusu Silme İşlemi
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var planToDelete = await _context.StudyPlans.FindAsync(id);
            if (planToDelete != null)
            {
                _context.StudyPlans.Remove(planToDelete);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"\"{planToDelete.TopicTitle}\" konusu veritabanından silindi.";
            }

            return RedirectToAction("Index");
        }

        // 4. Çalışılan Süreyi Güncelleme İşlemi (Hedefe ulaşılırsa otomatik Tamamlandı olur)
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

        // 5. View: Edit [GET] (Mevcut Çalışma Konusunu Güncelleme Formunu Açar)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await _context.StudyPlans.FindAsync(id);
            if (plan == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Priorities = GetPriorityItems();
            ViewBag.ExistingPlans = await _context.StudyPlans
                .AsNoTracking()
                .OrderByDescending(p => p.Id)
                .ToListAsync();
            return View(plan);
        }

        // 5. Edit [POST] (Güncellenen Çalışma Konusu Bilgilerini MSSQL Veritabanına Kaydeder)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StudyPlan plan)
        {
            var existingPlan = await _context.StudyPlans.FindAsync(plan.Id);
            if (existingPlan == null)
            {
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(plan.CourseName) || string.IsNullOrWhiteSpace(plan.TopicTitle))
            {
                ModelState.AddModelError("", "Lütfen ders adını ve çalışılacak konu başlığını giriniz.");
                ViewBag.Priorities = GetPriorityItems();
                ViewBag.ExistingPlans = await _context.StudyPlans
                    .AsNoTracking()
                    .OrderByDescending(p => p.Id)
                    .ToListAsync();
                return View(plan);
            }

            int plannedHours = Math.Max(1, plan.PlannedHours);
            int completedHours = Math.Max(0, plan.CompletedHours);

            // Daha önce tamamlanmamış bir konu kullanıcı tarafından "Tamamlandı" işaretlendiyse çalışılan süreyi hedefe eşitle
            bool newlyMarkedCompleted = !existingPlan.IsCompleted && plan.IsCompleted;
            if (newlyMarkedCompleted && completedHours < plannedHours)
            {
                completedHours = plannedHours;
            }

            existingPlan.CourseName = plan.CourseName.Trim();
            existingPlan.TopicTitle = plan.TopicTitle.Trim();
            existingPlan.Priority = string.IsNullOrWhiteSpace(plan.Priority) ? "Orta" : plan.Priority;
            existingPlan.PlannedHours = plannedHours;
            existingPlan.CompletedHours = completedHours;
            existingPlan.IsCompleted = existingPlan.CompletedHours >= existingPlan.PlannedHours;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"\"{existingPlan.CourseName} - {existingPlan.TopicTitle}\" çalışma planı başarıyla güncellendi.";
            return RedirectToAction("Index");
        }
    }
}
