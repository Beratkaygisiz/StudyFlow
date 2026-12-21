using Microsoft.EntityFrameworkCore;
using OCSTS.Models;

namespace OCSTS.Data
{
    /// <summary>
    /// VERİTABANI BAĞLAMI (OcstsDbContext — PostgreSQL 19 + EF Core 10):
    /// 7 adet 3NF normalize tabloyu ve 5 adet PostgreSQL View'ını Entity Framework Core ile eşler.
    /// Varsayılan olarak en az yetkili uygulama rolü (ocsts_app) ile bağlanır.
    /// </summary>
    public class OcstsDbContext : DbContext
    {
        public OcstsDbContext(DbContextOptions<OcstsDbContext> options)
            : base(options)
        {
        }

        // 7 Normalize Tablo (Entities)
        public DbSet<Semester> Semesters => Set<Semester>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Exam> Exams => Set<Exam>();
        public DbSet<StudyPlan> StudyPlans => Set<StudyPlan>();
        public DbSet<StudySession> StudySessions => Set<StudySession>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        // 5 PostgreSQL View (Keyless Query Types)
        public DbSet<UpcomingExamViewRow> UpcomingExamViews => Set<UpcomingExamViewRow>();
        public DbSet<CoursePerformanceViewRow> CoursePerformanceViews => Set<CoursePerformanceViewRow>();
        public DbSet<StudentStudyProgressViewRow> StudentStudyProgressViews => Set<StudentStudyProgressViewRow>();
        public DbSet<WeeklyStudyActivityViewRow> WeeklyStudyActivityViews => Set<WeeklyStudyActivityViewRow>();
        public DbSet<MaskedStudentViewRow> MaskedStudentViews => Set<MaskedStudentViewRow>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. semesters
            modelBuilder.Entity<Semester>(e =>
            {
                e.ToTable("semesters");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.Name).HasColumnName("name").HasMaxLength(80).IsRequired();
                e.Property(x => x.StartDate).HasColumnName("start_date").IsRequired();
                e.Property(x => x.EndDate).HasColumnName("end_date").IsRequired();
                e.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            });

            // 2. students
            modelBuilder.Entity<Student>(e =>
            {
                e.ToTable("students");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.StudentNo).HasColumnName("student_no").HasMaxLength(20).IsRequired();
                e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(120).IsRequired();
                e.Property(x => x.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
                e.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(25);
                e.Property(x => x.Department).HasColumnName("department").HasMaxLength(120).IsRequired();
                e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp without time zone");
            });

            // 3. courses
            modelBuilder.Entity<Course>(e =>
            {
                e.ToTable("courses");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.SemesterId).HasColumnName("semester_id");
                e.Property(x => x.CourseCode).HasColumnName("course_code").HasMaxLength(20).IsRequired();
                e.Property(x => x.CourseName).HasColumnName("course_name").HasMaxLength(150).IsRequired();
                e.Property(x => x.InstructorName).HasColumnName("instructor_name").HasMaxLength(120).IsRequired();
                e.Property(x => x.Credits).HasColumnName("credits").HasDefaultValue(4);

                e.HasOne(x => x.Semester)
                 .WithMany(s => s.Courses)
                 .HasForeignKey(x => x.SemesterId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // 4. exams
            modelBuilder.Entity<Exam>(e =>
            {
                e.ToTable("exams");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.StudentId).HasColumnName("student_id");
                e.Property(x => x.CourseId).HasColumnName("course_id");
                e.Property(x => x.ExamType).HasColumnName("exam_type").HasMaxLength(50).IsRequired();
                e.Property(x => x.ExamDate).HasColumnName("exam_date").HasColumnType("timestamp without time zone");
                e.Property(x => x.TargetScore).HasColumnName("target_score").HasDefaultValue(85);
                e.Property(x => x.ActualScore).HasColumnName("actual_score");
                e.Property(x => x.Description).HasColumnName("description").HasMaxLength(500);

                e.HasOne(x => x.Student)
                 .WithMany(s => s.Exams)
                 .HasForeignKey(x => x.StudentId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Course)
                 .WithMany(c => c.Exams)
                 .HasForeignKey(x => x.CourseId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // 5. study_plans
            modelBuilder.Entity<StudyPlan>(e =>
            {
                e.ToTable("study_plans");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.StudentId).HasColumnName("student_id");
                e.Property(x => x.CourseId).HasColumnName("course_id");
                e.Property(x => x.TopicTitle).HasColumnName("topic_title").HasMaxLength(200).IsRequired();
                e.Property(x => x.Priority).HasColumnName("priority").HasMaxLength(50).IsRequired();
                e.Property(x => x.PlannedHours).HasColumnName("planned_hours").HasDefaultValue(3);
                e.Property(x => x.CompletedHours).HasColumnName("completed_hours").HasDefaultValue(0);
                e.Property(x => x.IsCompleted).HasColumnName("is_completed").HasDefaultValue(false);

                e.HasOne(x => x.Student)
                 .WithMany(s => s.StudyPlans)
                 .HasForeignKey(x => x.StudentId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Course)
                 .WithMany(c => c.StudyPlans)
                 .HasForeignKey(x => x.CourseId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // 6. study_sessions
            modelBuilder.Entity<StudySession>(e =>
            {
                e.ToTable("study_sessions");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.StudyPlanId).HasColumnName("study_plan_id");
                e.Property(x => x.SessionDate).HasColumnName("session_date").HasColumnType("timestamp without time zone");
                e.Property(x => x.DurationHours).HasColumnName("duration_hours");
                e.Property(x => x.Notes).HasColumnName("notes").HasMaxLength(300);

                e.HasOne(x => x.StudyPlan)
                 .WithMany(p => p.StudySessions)
                 .HasForeignKey(x => x.StudyPlanId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // 7. audit_logs
            modelBuilder.Entity<AuditLog>(e =>
            {
                e.ToTable("audit_logs");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.TableName).HasColumnName("table_name").HasMaxLength(60);
                e.Property(x => x.Operation).HasColumnName("operation").HasMaxLength(30);
                e.Property(x => x.RecordId).HasColumnName("record_id");
                e.Property(x => x.Detail).HasColumnName("detail").HasMaxLength(400);
                e.Property(x => x.PerformedBy).HasColumnName("performed_by").HasMaxLength(80);
                e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp without time zone");
            });

            // VIEW 1: vw_upcoming_exams
            modelBuilder.Entity<UpcomingExamViewRow>(v =>
            {
                v.HasNoKey();
                v.ToView("vw_upcoming_exams");
                v.Property(x => x.ExamId).HasColumnName("exam_id");
                v.Property(x => x.StudentName).HasColumnName("student_name");
                v.Property(x => x.CourseCode).HasColumnName("course_code");
                v.Property(x => x.CourseName).HasColumnName("course_name");
                v.Property(x => x.SemesterName).HasColumnName("semester_name");
                v.Property(x => x.ExamType).HasColumnName("exam_type");
                v.Property(x => x.ExamDate).HasColumnName("exam_date");
                v.Property(x => x.DaysRemaining).HasColumnName("days_remaining");
                v.Property(x => x.TargetScore).HasColumnName("target_score");
                v.Property(x => x.ActualScore).HasColumnName("actual_score");
                v.Property(x => x.GradeStatus).HasColumnName("grade_status");
                v.Property(x => x.Description).HasColumnName("description");
            });

            // VIEW 2: vw_course_performance
            modelBuilder.Entity<CoursePerformanceViewRow>(v =>
            {
                v.HasNoKey();
                v.ToView("vw_course_performance");
                v.Property(x => x.CourseId).HasColumnName("course_id");
                v.Property(x => x.CourseCode).HasColumnName("course_code");
                v.Property(x => x.CourseName).HasColumnName("course_name");
                v.Property(x => x.Credits).HasColumnName("credits");
                v.Property(x => x.SemesterName).HasColumnName("semester_name");
                v.Property(x => x.TotalExams).HasColumnName("total_exams");
                v.Property(x => x.GradedExams).HasColumnName("graded_exams");
                v.Property(x => x.AvgTargetScore).HasColumnName("avg_target_score");
                v.Property(x => x.AvgActualScore).HasColumnName("avg_actual_score");
                v.Property(x => x.PerformanceLabel).HasColumnName("performance_label");
            });

            // VIEW 3: vw_student_study_progress
            modelBuilder.Entity<StudentStudyProgressViewRow>(v =>
            {
                v.HasNoKey();
                v.ToView("vw_student_study_progress");
                v.Property(x => x.StudentId).HasColumnName("student_id");
                v.Property(x => x.StudentName).HasColumnName("student_name");
                v.Property(x => x.CourseCode).HasColumnName("course_code");
                v.Property(x => x.CourseName).HasColumnName("course_name");
                v.Property(x => x.TotalTopics).HasColumnName("total_topics");
                v.Property(x => x.CompletedTopics).HasColumnName("completed_topics");
                v.Property(x => x.TotalPlannedHours).HasColumnName("total_planned_hours");
                v.Property(x => x.TotalCompletedHours).HasColumnName("total_completed_hours");
                v.Property(x => x.CompletionPercentage).HasColumnName("completion_percentage");
            });

            // VIEW 4: vw_weekly_study_activity
            modelBuilder.Entity<WeeklyStudyActivityViewRow>(v =>
            {
                v.HasNoKey();
                v.ToView("vw_weekly_study_activity");
                v.Property(x => x.SessionId).HasColumnName("session_id");
                v.Property(x => x.StudentName).HasColumnName("student_name");
                v.Property(x => x.CourseCode).HasColumnName("course_code");
                v.Property(x => x.CourseName).HasColumnName("course_name");
                v.Property(x => x.TopicTitle).HasColumnName("topic_title");
                v.Property(x => x.SessionDate).HasColumnName("session_date");
                v.Property(x => x.DurationHours).HasColumnName("duration_hours");
                v.Property(x => x.Notes).HasColumnName("notes");
            });

            // VIEW 5: vw_masked_students
            modelBuilder.Entity<MaskedStudentViewRow>(v =>
            {
                v.HasNoKey();
                v.ToView("vw_masked_students");
                v.Property(x => x.Id).HasColumnName("id");
                v.Property(x => x.MaskedStudentNo).HasColumnName("masked_student_no");
                v.Property(x => x.FullName).HasColumnName("full_name");
                v.Property(x => x.MaskedEmail).HasColumnName("masked_email");
                v.Property(x => x.MaskedPhone).HasColumnName("masked_phone");
                v.Property(x => x.Department).HasColumnName("department");
                v.Property(x => x.CreatedAt).HasColumnName("created_at");
            });
        }
    }
}
