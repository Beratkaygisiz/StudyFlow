# OCSTS — Öğrenci Çalışma ve Sınav Takip Sistemi (PostgreSQL 19 + ASP.NET Core MVC)

> Tüm 100 puanlık RDBMS (PostgreSQL) rubrik dokümantasyonu, ER diyagramı, SQL örnekleri ve bağlantı bilgileri [`README.md`](./README.md) ve [`SSET/README.md`](./SSET/README.md) dosyalarında yer almaktadır.

- **Veritabanı:** PostgreSQL 19 (`127.0.0.1:5432` → `ocsts_db`)
- **Kurulum Scripti:** `SSET/Database/OCSTS_PostgreSQL.sql`
- **Varlıklar (7 Tablo — 3NF):** `semesters`, `students`, `courses`, `exams`, `study_plans`, `study_sessions`, `audit_logs`
- **Kısıtlar:** `PK`, `FK (RESTRICT/CASCADE)`, `UNIQUE`, `CHECK`, `NOT NULL`, `DEFAULT` (5+ türde 14+ kısıt)
- **Performans:** 10 adet B-Tree, Composite, Partial ve Covering (`INCLUDE`) indeks
- **Programlama Nesneleri:** 3 Stored Procedure, 5 View, 5 UDF
- **Güvenlik & Maskeleme:** `ocsts_admin`, `ocsts_app`, `ocsts_viewer` rolleri ve `vw_masked_students`
