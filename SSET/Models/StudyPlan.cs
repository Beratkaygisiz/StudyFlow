using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OCSTS.Models
{
    /// <summary>
    /// VARLIK 5 (PostgreSQL Tablosu: study_plans)
    /// Öğrenci (StudentId FK) ve Ders (CourseId FK) ile ilişkili çalışma konuları.
    /// </summary>
    public class StudyPlan
    {
        public int Id { get; set; }

        [Display(Name = "Öğrenci")]
        public int StudentId { get; set; } = 1;

        [Display(Name = "Ders")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Lütfen çalışılacak konu başlığını giriniz.")]
        [StringLength(200)]
        [Display(Name = "Çalışılacak Konu Başlığı")]
        public string TopicTitle { get; set; } = "";

        [Required]
        [StringLength(50)]
        [Display(Name = "Öncelik Düzeyi")]
        public string Priority { get; set; } = "Orta";

        [Range(1, 500)]
        [Display(Name = "Hedeflenen Süre (Saat)")]
        public int PlannedHours { get; set; } = 3;

        [Range(0, 500)]
        [Display(Name = "Şu Ana Kadar Çalışılan Süre (Saat)")]
        public int CompletedHours { get; set; } = 0;

        [Display(Name = "Konu şimdiden tamamlandı olarak işaretlensin")]
        public bool IsCompleted { get; set; }

        public Student? Student { get; set; }
        public Course? Course { get; set; }
        public ICollection<StudySession> StudySessions { get; set; } = new List<StudySession>();

        [NotMapped]
        public string CourseName => Course?.CourseName ?? "Belirtilmemiş Ders";

        [NotMapped]
        public string CourseCode => Course?.CourseCode ?? "";
    }
}
