using System.ComponentModel.DataAnnotations;

namespace OCSTS.Models
{
    /// <summary>
    /// VARLIK 6 (PostgreSQL Tablosu: study_sessions)
    /// Bir çalışma konusuna ait bireysel çalışma oturumlarını tutar.
    /// Yeni oturumlar sp_log_study_session Stored Procedure'ü ile eklenir.
    /// </summary>
    public class StudySession
    {
        public int Id { get; set; }

        [Display(Name = "Çalışma Konusu")]
        public int StudyPlanId { get; set; }

        [Display(Name = "Oturum Tarihi")]
        public DateTime SessionDate { get; set; } = DateTime.Now;

        [Range(1, 24)]
        [Display(Name = "Çalışılan Süre (Saat)")]
        public int DurationHours { get; set; } = 1;

        [StringLength(300)]
        [Display(Name = "Oturum Notu")]
        public string? Notes { get; set; }

        public StudyPlan? StudyPlan { get; set; }
    }
}
