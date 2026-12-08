using System.ComponentModel.DataAnnotations;

namespace OCSTS.Models
{
    /// <summary>
    /// MODEL / ENTITY (Veri Tabanı Tablosu: Exams):
    /// Öğrencinin sınav bilgilerini temsil eden ve MSSQL (OCSTS) veritabanındaki
    /// Exams tablosuna Entity Framework Core ile eşlenen C# sınıfıdır.
    /// </summary>
    public class Exam
    {
        [Key]
        public int Id { get; set; }                                 // Birincil Anahtar (IDENTITY 1,1)

        [Required(ErrorMessage = "Lütfen ders adını giriniz.")]
        [StringLength(150)]
        [Display(Name = "Ders Adı")]
        public string CourseName { get; set; } = "";                // Ders Adı

        [Required]
        [StringLength(50)]
        [Display(Name = "Sınav Türü")]
        public string ExamType { get; set; } = "Vize";              // Sınav Türü (Vize, Final, Quiz, Proje / Ödev)

        [Display(Name = "Sınav Tarihi ve Saati")]
        public DateTime ExamDate { get; set; } = DateTime.Now.AddDays(7); // Sınav Tarihi

        [Range(0, 100)]
        [Display(Name = "Hedeflenen Not (0 - 100)")]
        public int TargetScore { get; set; } = 85;                  // Hedeflenen Not

        [Range(0, 100)]
        [Display(Name = "Alınan Gerçek Not")]
        public int? ActualScore { get; set; }                       // Alınan Not (Sınav sonrası girilir, NULL olabilir)

        [StringLength(500)]
        [Display(Name = "Çalışma Notu / Sınav Kapsamı")]
        public string? Description { get; set; }                    // Kısa Açıklama / Konu Kapsamı (NULL olabilir)
    }
}
