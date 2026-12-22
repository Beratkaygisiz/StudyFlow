using System.ComponentModel.DataAnnotations;

namespace OCSTS.Models
{
    /// <summary>
    /// VARLIK 3 (PostgreSQL Tablosu: courses)
    /// Dersleri dönem (SemesterId FK) ile ilişkilendirerek 3NF bütünlüğü sağlar.
    /// </summary>
    public class Course
    {
        public int Id { get; set; }

        [Display(Name = "Akademik Dönem")]
        public int SemesterId { get; set; }

        [Required(ErrorMessage = "Ders kodu zorunludur.")]
        [StringLength(20)]
        [Display(Name = "Ders Kodu")]
        public string CourseCode { get; set; } = "";

        [Required(ErrorMessage = "Ders adı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Ders Adı")]
        public string CourseName { get; set; } = "";

        [Required]
        [StringLength(120)]
        [Display(Name = "Öğretim Elemanı")]
        public string InstructorName { get; set; } = "Dr. Öğr. Üyesi";

        [Range(1, 15)]
        [Display(Name = "Kredi")]
        public int Credits { get; set; } = 4;

        public Semester? Semester { get; set; }
        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
        public ICollection<StudyPlan> StudyPlans { get; set; } = new List<StudyPlan>();
    }
}
