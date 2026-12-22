using System.ComponentModel.DataAnnotations;

namespace OCSTS.Models
{
    /// <summary>
    /// VARLIK 7 (PostgreSQL Tablosu: audit_logs)
    /// Stored Procedure'ler tarafından oluşturulan sınav notu, çalışma oturumu
    /// ve ders kayıt işlemlerinin denetim günlüğünü tutar.
    /// </summary>
    public class AuditLog
    {
        public int Id { get; set; }

        [StringLength(60)]
        public string TableName { get; set; } = "";

        [StringLength(30)]
        public string Operation { get; set; } = "";

        public int RecordId { get; set; }

        [StringLength(400)]
        public string Detail { get; set; } = "";

        [StringLength(80)]
        public string PerformedBy { get; set; } = "";

        public DateTime CreatedAt { get; set; }
    }
}
