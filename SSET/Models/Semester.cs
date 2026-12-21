using System.ComponentModel.DataAnnotations;

namespace OCSTS.Models
{
    /// <summary>
    /// VARLIK 1 (PostgreSQL Tablosu: semesters)
    /// Akademik dönem bilgilerini tutar (3NF normalizasyon).
    /// </summary>
    public class Semester
    {
        public int Id { get; set; }

        [Required]
        [StringLength(80)]
        [Display(Name = "Dönem Adı")]
        public string Name { get; set; } = "";

        [Display(Name = "Başlangıç Tarihi")]
        public DateOnly StartDate { get; set; }

        [Display(Name = "Bitiş Tarihi")]
        public DateOnly EndDate { get; set; }

        [Display(Name = "Aktif Dönem")]
        public bool IsActive { get; set; } = true;

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
