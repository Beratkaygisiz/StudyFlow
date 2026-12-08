using System.ComponentModel.DataAnnotations;

namespace OCSTS.Models
{
    /// <summary>
    /// MODEL / ENTITY (Veri Tabanı Tablosu: StudyPlans):
    /// Öğrencinin çalışma planı konularını temsil eden ve MSSQL (OCSTS) veritabanındaki
    /// StudyPlans tablosuna Entity Framework Core ile eşlenen C# sınıfıdır.
    /// </summary>
    public class StudyPlan
    {
        [Key]
        public int Id { get; set; }                                 // Birincil Anahtar (IDENTITY 1,1)

        [Required(ErrorMessage = "Lütfen ders adını giriniz.")]
        [StringLength(150)]
        [Display(Name = "Ders Adı")]
        public string CourseName { get; set; } = "";                // Ders Adı

        [Required(ErrorMessage = "Lütfen çalışılacak konu başlığını giriniz.")]
        [StringLength(200)]
        [Display(Name = "Çalışılacak Konu Başlığı")]
        public string TopicTitle { get; set; } = "";                // Konu Başlığı

        [Required]
        [StringLength(50)]
        [Display(Name = "Öncelik Düzeyi")]
        public string Priority { get; set; } = "Orta";              // Öncelik (Yüksek, Orta, Düşük)

        [Range(1, 500)]
        [Display(Name = "Hedeflenen Süre (Saat)")]
        public int PlannedHours { get; set; } = 3;                  // Planlanan Çalışma Süresi (Saat)

        [Range(0, 500)]
        [Display(Name = "Şu Ana Kadar Çalışılan Süre (Saat)")]
        public int CompletedHours { get; set; } = 0;                // Gerçekte Çalışılan Süre (Saat)

        [Display(Name = "Konu şimdiden tamamlandı olarak işaretlensin")]
        public bool IsCompleted { get; set; }                       // Tamamlandı mı? (1: Evet, 0: Hayır)
    }
}
