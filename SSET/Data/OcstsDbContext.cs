using Microsoft.EntityFrameworkCore;
using OCSTS.Models;

namespace OCSTS.Data
{
    /// <summary>
    /// VERİTABANI BAĞLAMI (OcstsDbContext):
    /// ASP.NET Core MVC uygulaması ile MSSQL Server ((localdb)\OCSTS -> OCSTS veritabanı)
    /// arasındaki bağlantıyı ve tablo eşlemelerini Entity Framework Core üzerinden yönetir.
    /// </summary>
    public class OcstsDbContext : DbContext
    {
        public OcstsDbContext(DbContextOptions<OcstsDbContext> options)
            : base(options)
        {
        }

        // MSSQL "Exams" tablosuna karşılık gelen DbSet
        public DbSet<Exam> Exams => Set<Exam>();

        // MSSQL "StudyPlans" tablosuna karşılık gelen DbSet
        public DbSet<StudyPlan> StudyPlans => Set<StudyPlan>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Exams tablosu şema ve varsayılan değer (DEFAULT) ayarları
            // (MSSQL/SSMS üzerinden elle veri eklerken opsiyonel sütunlara otomatik varsayılan değer atanır)
            modelBuilder.Entity<Exam>(entity =>
            {
                entity.ToTable("Exams");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CourseName).IsRequired().HasMaxLength(150);
                entity.Property(e => e.ExamType).IsRequired().HasMaxLength(50).HasDefaultValue("Vize");
                entity.Property(e => e.ExamDate).HasColumnType("datetime2").IsRequired();
                entity.Property(e => e.TargetScore).IsRequired().HasDefaultValue(85);
                entity.Property(e => e.ActualScore).IsRequired(false);
                entity.Property(e => e.Description).HasMaxLength(500).IsRequired(false);
            });

            // StudyPlans tablosu şema ve varsayılan değer (DEFAULT) ayarları
            modelBuilder.Entity<StudyPlan>(entity =>
            {
                entity.ToTable("StudyPlans");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.CourseName).IsRequired().HasMaxLength(150);
                entity.Property(p => p.TopicTitle).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Priority).IsRequired().HasMaxLength(50).HasDefaultValue("Orta");
                entity.Property(p => p.PlannedHours).IsRequired().HasDefaultValue(3);
                entity.Property(p => p.CompletedHours).IsRequired().HasDefaultValue(0);
                entity.Property(p => p.IsCompleted).IsRequired().HasDefaultValue(false);
            });
        }
    }
}
