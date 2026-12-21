namespace OCSTS.Models
{
    // =========================================================================
    // 5 ADET POSTGRESQL VIEW'INA KARŞILIK GELEN ANAHTARSIZ (KEYLESS) MODELLER
    // =========================================================================

    // VIEW 1: vw_upcoming_exams
    public class UpcomingExamViewRow
    {
        public int ExamId { get; set; }
        public string StudentName { get; set; } = "";
        public string CourseCode { get; set; } = "";
        public string CourseName { get; set; } = "";
        public string SemesterName { get; set; } = "";
        public string ExamType { get; set; } = "";
        public DateTime ExamDate { get; set; }
        public int DaysRemaining { get; set; }
        public int TargetScore { get; set; }
        public int? ActualScore { get; set; }
        public string GradeStatus { get; set; } = "";
        public string? Description { get; set; }
    }

    // VIEW 2: vw_course_performance
    public class CoursePerformanceViewRow
    {
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = "";
        public string CourseName { get; set; } = "";
        public int Credits { get; set; }
        public string SemesterName { get; set; } = "";
        public int TotalExams { get; set; }
        public int GradedExams { get; set; }
        public decimal AvgTargetScore { get; set; }
        public decimal? AvgActualScore { get; set; }
        public string PerformanceLabel { get; set; } = "";
    }

    // VIEW 3: vw_student_study_progress
    public class StudentStudyProgressViewRow
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = "";
        public string CourseCode { get; set; } = "";
        public string CourseName { get; set; } = "";
        public int TotalTopics { get; set; }
        public int CompletedTopics { get; set; }
        public int TotalPlannedHours { get; set; }
        public int TotalCompletedHours { get; set; }
        public int CompletionPercentage { get; set; }
    }

    // VIEW 4: vw_weekly_study_activity
    public class WeeklyStudyActivityViewRow
    {
        public int SessionId { get; set; }
        public string StudentName { get; set; } = "";
        public string CourseCode { get; set; } = "";
        public string CourseName { get; set; } = "";
        public string TopicTitle { get; set; } = "";
        public DateTime SessionDate { get; set; }
        public int DurationHours { get; set; }
        public string? Notes { get; set; }
    }

    // VIEW 5: vw_masked_students
    public class MaskedStudentViewRow
    {
        public int Id { get; set; }
        public string MaskedStudentNo { get; set; } = "";
        public string FullName { get; set; } = "";
        public string MaskedEmail { get; set; } = "";
        public string MaskedPhone { get; set; } = "";
        public string Department { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }

    // PostgreSQL pg_indexes performans bilgi satırı
    public class DatabaseIndexInfo
    {
        public string TableName { get; set; } = "";
        public string IndexName { get; set; } = "";
        public string IndexDef { get; set; } = "";
    }

    // Analytics / Raporlar & Güvenlik sayfası ana ViewModel'i
    public class AnalyticsDashboardViewModel
    {
        public string ActiveRoleMode { get; set; } = "viewer"; // "viewer" (ocsts_viewer) veya "admin" (ocsts_admin)
        public string ActiveDbUser { get; set; } = "";
        public string ViewerRawTableTestResult { get; set; } = "";

        public List<UpcomingExamViewRow> UpcomingExams { get; set; } = new();
        public List<CoursePerformanceViewRow> CoursePerformances { get; set; } = new();
        public List<StudentStudyProgressViewRow> StudyProgresses { get; set; } = new();
        public List<WeeklyStudyActivityViewRow> WeeklyActivities { get; set; } = new();
        public List<MaskedStudentViewRow> MaskedStudents { get; set; } = new();
        public List<Student> AdminRawStudents { get; set; } = new();
        public List<AuditLog> RecentAuditLogs { get; set; } = new();
        public List<DatabaseIndexInfo> DatabaseIndexes { get; set; } = new();
    }
}
