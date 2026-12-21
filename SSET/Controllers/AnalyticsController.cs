using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using OCSTS.Data;
using OCSTS.Models;

namespace OCSTS.Controllers
{
    /// <summary>
    /// MODÜL 04 — VERİTABANI RAPORLARI, PERFORMANS VE YETKİLENDİRME MERKEZİ (AnalyticsController):
    /// 5 PostgreSQL View'ını, 5 UDF sonucunu, Stored Procedure denetim günlüklerini (audit_logs),
    /// canlı pg_indexes performans indekslerini ve rol bazlı yetkilendirme/maskelemeyi
    /// (ocsts_viewer vs ocsts_admin) gerçek PostgreSQL bağlantılarıyla sergiler.
    /// </summary>
    public class AnalyticsController : Controller
    {
        private readonly IConfiguration _configuration;

        public AnalyticsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string role = "viewer")
        {
            bool isAdminMode = string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase);
            string connKey = isAdminMode ? "AdminConnection" : "ViewerConnection";
            string connString = _configuration.GetConnectionString(connKey)
                ?? _configuration.GetConnectionString("DefaultConnection")!;

            var optionsBuilder = new DbContextOptionsBuilder<OcstsDbContext>();
            optionsBuilder.UseNpgsql(connString);

            await using var roleContext = new OcstsDbContext(optionsBuilder.Options);

            var vm = new AnalyticsDashboardViewModel
            {
                ActiveRoleMode = isAdminMode ? "admin" : "viewer",
                ActiveDbUser = isAdminMode ? "ocsts_admin" : "ocsts_viewer"
            };

            // 1. Her iki rol de 5 PostgreSQL View'ını doğrudan okuyabilir
            vm.UpcomingExams = await roleContext.UpcomingExamViews
                .OrderBy(x => x.ExamDate)
                .ToListAsync();

            vm.CoursePerformances = await roleContext.CoursePerformanceViews
                .OrderBy(x => x.CourseCode)
                .ToListAsync();

            vm.StudyProgresses = await roleContext.StudentStudyProgressViews
                .OrderBy(x => x.StudentName)
                .ThenBy(x => x.CourseCode)
                .ToListAsync();

            vm.WeeklyActivities = await roleContext.WeeklyStudyActivityViews
                .OrderByDescending(x => x.SessionDate)
                .Take(12)
                .ToListAsync();

            vm.MaskedStudents = await roleContext.MaskedStudentViews
                .OrderBy(x => x.Id)
                .ToListAsync();

            // 2. Yetkilendirme ve Maskeleme Canlı Testi
            if (isAdminMode)
            {
                vm.AdminRawStudents = await roleContext.Students
                    .AsNoTracking()
                    .OrderBy(s => s.Id)
                    .ToListAsync();

                vm.RecentAuditLogs = await roleContext.AuditLogs
                    .AsNoTracking()
                    .OrderByDescending(a => a.CreatedAt)
                    .Take(10)
                    .ToListAsync();

                vm.ViewerRawTableTestResult = "ocsts_admin rolü ile bağlanıldı: Ham students ve audit_logs tablolarına tam erişim açık.";
            }
            else
            {
                // Kısıtlı ocsts_viewer rolü ile ham students tablosunu okumaya çalış ve PostgreSQL'in engellediğini kanıtla
                try
                {
                    _ = await roleContext.Students.AsNoTracking().CountAsync();
                    vm.ViewerRawTableTestResult = "Beklenmeyen erişim.";
                }
                catch (PostgresException pgEx)
                {
                    vm.ViewerRawTableTestResult = $"PostgreSQL Engelledi ({pgEx.SqlState}): {pgEx.MessageText}";
                }
            }

            // 3. Sorgu Performansı İndeks Listesi (pg_indexes sistem kataloğundan canlı okuma)
            await using var npgConn = new NpgsqlConnection(connString);
            await npgConn.OpenAsync();
            await using (var cmd = new NpgsqlCommand(@"
                SELECT tablename, indexname, indexdef
                FROM pg_indexes
                WHERE schemaname = 'public' AND indexname LIKE 'idx_%'
                ORDER BY tablename, indexname;", npgConn))
            {
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    vm.DatabaseIndexes.Add(new DatabaseIndexInfo
                    {
                        TableName = reader.GetString(0),
                        IndexName = reader.GetString(1),
                        IndexDef = reader.GetString(2)
                    });
                }
            }

            return View(vm);
        }
    }
}
