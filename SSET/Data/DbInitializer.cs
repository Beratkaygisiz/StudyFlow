using System.Text.Json;
using OCSTS.Models;

namespace OCSTS.Data
{
    /// <summary>
    /// VERİTABANI BAŞLATICI VE VERİ TAŞIYICI (DbInitializer):
    /// Uygulama başlatıldığında MSSQL'de OCSTS veritabanı ve tabloları (Exams, StudyPlans)
    /// yoksa otomatik oluşturur. Tablolar boşsa mevcut JSON verilerini (exams.json / studyplans.json)
    /// veya varsayılan örnek kayıtları MSSQL tablolarına tek seferlik aktarır.
    /// </summary>
    public static class DbInitializer
    {
        public static void Initialize(OcstsDbContext context, string contentRootPath)
        {
            // Veritabanı veya tablolar yoksa otomatik oluşturur
            context.Database.EnsureCreated();

            // 1. Exams tablosu boşsa mevcut exams.json verilerini (veya örnek verileri) aktar
            if (!context.Exams.Any())
            {
                var exams = LoadExamsFromJson(Path.Combine(contentRootPath, "exams.json"));
                if (exams.Count == 0)
                {
                    exams = new List<Exam>
                    {
                        new Exam { CourseName = "Web Programlama", ExamType = "Vize", ExamDate = DateTime.Now.AddDays(14), TargetScore = 90, ActualScore = null, Description = "MVC Mimarisi, ViewComponent, PartialView ve HtmlHelpers" },
                        new Exam { CourseName = "Veri Tabanı", ExamType = "Quiz", ExamDate = DateTime.Now.AddDays(-8), TargetScore = 80, ActualScore = 88, Description = "SQL Sorguları Değerlendirildi" },
                        new Exam { CourseName = "Algoritmalar", ExamType = "Final", ExamDate = DateTime.Now.AddDays(-2), TargetScore = 85, ActualScore = null, Description = "Graf Yapıları ve Ağaç Gezinme" }
                    };
                }

                // IDENTITY(1,1) kolonunun MSSQL tarafından otomatik üretilmesi için Id sıfırlanır
                foreach (var exam in exams)
                {
                    exam.Id = 0;
                    exam.ExamType = string.IsNullOrWhiteSpace(exam.ExamType) ? "Vize" : exam.ExamType;
                }

                context.Exams.AddRange(exams);
                context.SaveChanges();
            }

            // 2. StudyPlans tablosu boşsa mevcut studyplans.json verilerini (veya örnek verileri) aktar
            if (!context.StudyPlans.Any())
            {
                var plans = LoadStudyPlansFromJson(Path.Combine(contentRootPath, "studyplans.json"));
                if (plans.Count == 0)
                {
                    plans = new List<StudyPlan>
                    {
                        new StudyPlan { CourseName = "Web Programlama", TopicTitle = "MVC Mimarisi ve Controller", Priority = "Yüksek", PlannedHours = 4, CompletedHours = 4, IsCompleted = true },
                        new StudyPlan { CourseName = "Web Programlama", TopicTitle = "Razor, ViewComponent ve PartialView", Priority = "Yüksek", PlannedHours = 3, CompletedHours = 3, IsCompleted = true },
                        new StudyPlan { CourseName = "Veri Tabanı", TopicTitle = "SQL Sorguları ve Normalizasyon", Priority = "Orta", PlannedHours = 5, CompletedHours = 2, IsCompleted = false },
                        new StudyPlan { CourseName = "Algoritmalar", TopicTitle = "Sıralama ve Arama Algoritmaları", Priority = "Orta", PlannedHours = 4, CompletedHours = 0, IsCompleted = false }
                    };
                }

                foreach (var plan in plans)
                {
                    plan.Id = 0;
                    plan.Priority = string.IsNullOrWhiteSpace(plan.Priority) ? "Orta" : plan.Priority;
                    plan.PlannedHours = Math.Max(1, plan.PlannedHours);
                    plan.CompletedHours = Math.Max(0, plan.CompletedHours);
                    plan.IsCompleted = plan.IsCompleted || plan.CompletedHours >= plan.PlannedHours;
                }

                context.StudyPlans.AddRange(plans);
                context.SaveChanges();
            }
        }

        private static List<Exam> LoadExamsFromJson(string jsonPath)
        {
            if (!File.Exists(jsonPath)) return new List<Exam>();
            try
            {
                var json = File.ReadAllText(jsonPath);
                return JsonSerializer.Deserialize<List<Exam>>(json) ?? new List<Exam>();
            }
            catch
            {
                return new List<Exam>();
            }
        }

        private static List<StudyPlan> LoadStudyPlansFromJson(string jsonPath)
        {
            if (!File.Exists(jsonPath)) return new List<StudyPlan>();
            try
            {
                var json = File.ReadAllText(jsonPath);
                return JsonSerializer.Deserialize<List<StudyPlan>>(json) ?? new List<StudyPlan>();
            }
            catch
            {
                return new List<StudyPlan>();
            }
        }
    }
}
