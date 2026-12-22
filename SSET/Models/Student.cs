using System.ComponentModel.DataAnnotations;

namespace OCSTS.Models
{
    /// <summary>
    /// VARLIK 2 (PostgreSQL Tablosu: students)
    /// Öğrenci bilgilerini tutar. Hassas alanlar (student_no, email, phone)
    /// kısıtlı roller için vw_masked_students görünümü ile maskelenir.
    /// </summary>
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Öğrenci numarası zorunludur.")]
        [StringLength(20)]
        [Display(Name = "Öğrenci Numarası")]
        public string StudentNo { get; set; } = "";

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(120)]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [StringLength(150)]
        [Display(Name = "E-Posta Adresi")]
        public string Email { get; set; } = "";

        [StringLength(25)]
        [Display(Name = "Telefon")]
        public string? Phone { get; set; }

        [Required]
        [StringLength(120)]
        [Display(Name = "Bölüm")]
        public string Department { get; set; } = "Bilgisayar Mühendisliği";

        [Display(Name = "Kayıt Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
        public ICollection<StudyPlan> StudyPlans { get; set; } = new List<StudyPlan>();
    }
}
