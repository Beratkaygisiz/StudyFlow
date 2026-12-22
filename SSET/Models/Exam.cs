using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OCSTS.Models
{
    /// <summary>
    /// VARLIK 4 (PostgreSQL Tablosu: exams)
    /// Öğrenci (StudentId FK) ve Ders (CourseId FK) ile ilişkili 3NF sınav tablosu.
    /// </summary>
    public class Exam
    {
        public int Id { get; set; }

        [Display(Name = "Öğrenci")]
        public int StudentId { get; set; } = 1;

        [Display(Name = "Ders")]
        public int CourseId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Sınav Türü")]
        public string ExamType { get; set; } = "Vize";

        [Display(Name = "Sınav Tarihi ve Saati")]
        public DateTime ExamDate { get; set; } = DateTime.Now.AddDays(7);

        [Range(0, 100)]
        [Display(Name = "Hedeflenen Not (0 - 100)")]
        public int TargetScore { get; set; } = 85;

        [Range(0, 100)]
        [Display(Name = "Alınan Gerçek Not")]
        public int? ActualScore { get; set; }

        [StringLength(500)]
        [Display(Name = "Çalışma Notu / Sınav Kapsamı")]
        public string? Description { get; set; }

        public Student? Student { get; set; }
        public Course? Course { get; set; }

        // Arayüz ve PartialView uyumu için normalize Course üzerinden okunan yardımcı özellikler
        [NotMapped]
        public string CourseName => Course?.CourseName ?? "Belirtilmemiş Ders";

        [NotMapped]
        public string CourseCode => Course?.CourseCode ?? "";
    }
}
