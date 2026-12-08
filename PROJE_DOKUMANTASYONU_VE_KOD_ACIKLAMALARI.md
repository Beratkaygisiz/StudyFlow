# OCSTS — Öğrenci Çalışma ve Sınav Takip Sistemi

> Bu dokümanın en güncel Kısım 1 + Kısım 2 + Kısım 3 (MSSQL & Entity Framework Core) tam sürümü [`README.md`](./README.md) ve [`SSET/README.md`](./SSET/README.md) dosyalarında yer almaktadır.

---

## Güncel Mimari Özeti

1. **MSSQL Veritabanı & Entity Framework Core (`Kısım 3`):**
   - Sunucu: `(localdb)\OCSTS` | Veritabanı: `OCSTS` | Kullanıcı: `OCSTS` | Şifre: `Ruhi1234`
   - Tablolar: `dbo.Exams` ve `dbo.StudyPlans` (`SSET/Data/OcstsDbContext.cs`, `SSET/Data/DbInitializer.cs`, `SSET/Database/OCSTS_Database.sql`).
   - Tüm sınav ve çalışma planı verileri JSON dosyalarından MSSQL veritabanına taşınmıştır; tüm listeleme, ekleme, güncelleme (`Edit`) ve silme işlemleri doğrudan SQL Server üzerinde gerçekleşir.
2. **ViewComponent (`AcademicSummaryViewComponent`):**
   - `OcstsDbContext` üzerinden canlı veritabanı istatistiklerini hesaplar ve `Home/Index` (`full`), `Exam/Index` (`exams`), `StudyPlan/Index` (`study`), `Home/About` (`compact`) olmak üzere 4 farklı sayfada gösterilir.
3. **PartialView (`_ExamCardPartial`, `_StudyPlanCardPartial`, `_AlertMessagePartial`):**
   - Ana Sayfa vitrininde ve Ekle/Güncelle sayfalarının sağ önizleme panellerinde tekrar kullanılır.
4. **HtmlHelpers ile Form Elemanları & Güncelleme (`Edit`) Özelliği:**
   - Tüm ekleme (`Create`), güncelleme (`Edit`), not girişi (`UpdateScore`) ve süre güncelleme (`UpdateHours`) formları `HtmlHelpers` ile oluşturulmuştur.
