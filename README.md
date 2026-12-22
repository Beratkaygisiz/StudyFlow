# OCSTS — Öğrenci Çalışma ve Sınav Takip Sistemi
> **Tek bir yerden planla, takip et, düzenle.**  
> **ASP.NET Core MVC (.NET 10.0) + PostgreSQL 19 (RDBMS) + Entity Framework Core (`Npgsql`)** ile geliştirilmiş, **100 Puanlık RDBMS (PostgreSQL) Proje İsterlerinin** tamamını karşılayan öğrenci çalışma ve sınav takip sistemi.

---

## 📌 Proje Genel Bilgileri
- **Proje Adı:** OCSTS (Öğrenci Çalışma ve Sınav Takip Sistemi)
- **Veritabanı Motoru:** PostgreSQL 19.0 (`ocsts_db`, Port `5432`)
- **Backend / ORM:** ASP.NET Core MVC (.NET 10.0) + `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4
- **Frontend:** Bootstrap 5.3 + Bootstrap Icons + Plus Jakarta Sans + Açık/Koyu Mod (`site.css`)
- **Ana SQL Kurulum Dosyası:** `SSET/Database/OCSTS_PostgreSQL.sql`
- **Solution Dosyası:** `OCSTS.slnx` / `SSET.slnx`

---

## ✅ 100 Puanlık RDBMS (PostgreSQL) Rubrik Karşılama Tablosu

| # | Değerlendirme Kriteri | Puan | OCSTS Projesindeki Uygulama ve Dosya Konumu |
| :-: | :--- | :-: | :--- |
| 1 | **En az 6 adet varlık kullanımı** | 10 | **7 adet tablo:** `semesters`, `students`, `courses`, `exams`, `study_plans`, `study_sessions`, `audit_logs` (`OCSTS_PostgreSQL.sql`, `SSET/Models/`) |
| 2 | **Normalizasyon (3NF) ve ER modeli** | 10 | Tekrarsız 3NF tasarım (`courses → semesters`, `exams/study_plans → students & courses`, `study_sessions → study_plans`) + aşağıdaki ER diyagramı |
| 3 | **Anahtar ve veri bütünlüğü stratejisi** | 10 | Tüm tablolarda `IDENTITY PRIMARY KEY`, `FOREIGN KEY` (`ON DELETE RESTRICT` ile aktif ders koruması, `ON DELETE CASCADE` ile bağımlı oturum temizliği) |
| 4 | **En az 3 farklı türde, en az 5 adet Constraint** | 10 | **5 farklı türde 14+ kısıt:** `PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE` (3 adet), `CHECK` (9 adet), `NOT NULL` & `DEFAULT` |
| 5 | **Sorgu performansı stratejileri** | 10 | **10 adet özel indeks:** B-Tree FK indeksleri, Composite, Partial (`WHERE actual_score IS NULL`, `WHERE is_completed = FALSE`) ve Covering (`INCLUDE`) + `EXPLAIN ANALYZE` |
| 6 | **En az 2 Stored Procedure** | 10 | **3 adet Stored Procedure:** `sp_record_exam_score` (Sınav notu + audit log), `sp_log_study_session` (Oturum + otomatik tamamlanma + audit log), `sp_register_course_with_exam` |
| 7 | **En az 5 View kullanımı** | 10 | **5 adet View:** `vw_upcoming_exams`, `vw_course_performance`, `vw_student_study_progress`, `vw_weekly_study_activity`, `vw_masked_students` (tümü `/Analytics` sayfasında canlı gösterilir) |
| 8 | **En az 2 Kullanıcı Tanımlı Fonksiyon (UDF)** | 10 | **5 adet UDF:** `fn_completion_percentage`, `fn_grade_status`, `fn_mask_email`, `fn_mask_phone`, `fn_mask_student_no` |
| 9 | **Yetkilendirme ve maskeleme operasyonları** | 10 | **3 PostgreSQL rolü (`ocsts_admin`, `ocsts_app`, `ocsts_viewer`)** + `GRANT`/`REVOKE` + PII maskeleme + `/Analytics` sayfasında canlı yetki/maskeleme testi |
| 10 | **Ön yüz tasarımı** | 10 | Responsive Bootstrap 5 arayüzü, Açık/Koyu Mod, `ViewComponent`, `PartialView`, `HtmlHelpers`, Ders/Sınav/Çalışma Planı CRUD + Rapor & Güvenlik Merkezi |

---

## 🗺️ Varlık-İlişki Diyagramı (3NF ER Modeli — 7 Varlık)

```mermaid
erDiagram
    semesters ||--o{ courses : "has (RESTRICT)"
    students  ||--o{ exams : "takes (CASCADE)"
    courses   ||--o{ exams : "scheduled_for (RESTRICT)"
    students  ||--o{ study_plans : "owns (CASCADE)"
    courses   ||--o{ study_plans : "covers (RESTRICT)"
    study_plans ||--o{ study_sessions : "logged_in (CASCADE)"

    semesters {
        int id PK
        varchar name UK
        date start_date
        date end_date
        boolean is_active
    }
    students {
        int id PK
        varchar student_no UK
        varchar full_name
        varchar email UK
        varchar phone
        varchar department
        timestamp created_at
    }
    courses {
        int id PK
        int semester_id FK
        varchar course_code
        varchar course_name
        varchar instructor_name
        int credits
    }
    exams {
        int id PK
        int student_id FK
        int course_id FK
        varchar exam_type
        timestamp exam_date
        int target_score
        int actual_score
        varchar description
    }
    study_plans {
        int id PK
        int student_id FK
        int course_id FK
        varchar topic_title
        varchar priority
        int planned_hours
        int completed_hours
        boolean is_completed
    }
    study_sessions {
        int id PK
        int study_plan_id FK
        timestamp session_date
        int duration_hours
        varchar notes
    }
    audit_logs {
        int id PK
        varchar table_name
        varchar operation
        int record_id
        varchar detail
        varchar performed_by
        timestamp created_at
    }
```

---

## 🔐 PostgreSQL Bağlantı Bilgileri, Roller ve Maskeleme

### pgAdmin 4 Bağlantı Bilgileri
| Alan | Değer |
| :--- | :--- |
| **Host / Port** | `127.0.0.1` (veya `localhost`) / `5432` |
| **Veritabanı (Database)** | `ocsts_db` |
| **Superuser** | `postgres` / Şifre: `Ruhi1234` |
| **Yönetici Rolü** | `ocsts_admin` / Şifre: `Ruhi1234` *(Tüm tablo, view, SP, UDF tam yetki)* |
| **Uygulama Rolü (Varsayılan)** | `ocsts_app` / Şifre: `Ruhi1234` *(En az yetki: CRUD + View + SP/UDF; DDL yok)* |
| **Kısıtlı İzleyici Rolü** | `ocsts_viewer` / Şifre: `Ruhi1234` *(Ham `students` ve `audit_logs` YASAK; yalnızca 5 View okuma yetkisi)* |

### Yetkilendirme ve Maskeleme Testi (`psql` / pgAdmin Query Tool)
```sql
-- ocsts_viewer rolü ile bağlandığınızda:
SELECT * FROM students;            -- HATA: permission denied for table students
SELECT * FROM vw_masked_students;  -- BAŞARILI: 2023****01 | yu********@universite.edu.tr | 0532 *** ** 91
```

---

## ⚡ Sorgu Performansı (İndeksler & `EXPLAIN ANALYZE`)

```sql
-- Partial Index kullanımı (idx_exams_pending_score):
EXPLAIN ANALYZE
SELECT id, course_id, exam_date, target_score
FROM exams
WHERE actual_score IS NULL
ORDER BY exam_date;

-- Covering Index (idx_exams_course_scores) ile ders performans sorgusu:
EXPLAIN ANALYZE
SELECT course_id, AVG(target_score), AVG(actual_score)
FROM exams
GROUP BY course_id;
```

---

## 🧩 Stored Procedure, View ve UDF Kullanım Örnekleri

```sql
-- 1. Stored Procedure: Sınav notu kaydetme + audit_logs yazma
CALL sp_record_exam_score(1, 91, 'ocsts_admin');

-- 2. Stored Procedure: Çalışma oturumu ekleme + süreyi artırma + otomatik tamamlama
CALL sp_log_study_session(3, 1, 'İndeksleme ve EXPLAIN ANALYZE tekrar edildi', 'ocsts_app');

-- 3. UDF Kullanımı:
SELECT fn_completion_percentage(4, 5) AS yuzde,
       fn_grade_status(92, 85) AS basari_durumu,
       fn_mask_email('yusuf.arda@universite.edu.tr') AS maskeli_eposta;

-- 4. 5 View Sorgulama:
SELECT * FROM vw_upcoming_exams;
SELECT * FROM vw_course_performance;
SELECT * FROM vw_student_study_progress;
SELECT * FROM vw_weekly_study_activity;
SELECT * FROM vw_masked_students;
```

---

## 🛠️ Projeyi Çalıştırma Adımları

1. PostgreSQL 19 hizmetinin (`postgresql-x64-19`) çalıştığından emin olun.
2. Veritabanını sıfırdan kurmak isterseniz `SSET/Database/OCSTS_PostgreSQL.sql` scriptini `ocsts_db` üzerinde çalıştırın.
3. Visual Studio'da `OCSTS.slnx` dosyasını açıp **F5** (veya **Ctrl + F5**) tuşuna basın.
4. Menüden **Ana Sayfa**, **Dersler**, **Sınavlar**, **Çalışma Planı**, **Rapor & Güvenlik** ve **Hakkında** ekranlarını inceleyebilirsiniz.
