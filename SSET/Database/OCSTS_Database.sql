-- ============================================================================
-- OCSTS (Öğrenci Çalışma ve Sınav Takip Sistemi) — MSSQL Veritabanı Kurulumu
-- Sunucu (Server) : (localdb)\OCSTS
-- Veritabanı (DB) : OCSTS
-- Kullanıcı (User): OCSTS
-- Şifre (Password): Ruhi1234
-- ============================================================================

IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = N'OCSTS')
BEGIN
    CREATE DATABASE [OCSTS];
END
GO

USE [OCSTS];
GO

-- 1. SINAVLAR TABLOSU (Exams)
IF OBJECT_ID(N'dbo.Exams', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Exams (
        Id           INT            IDENTITY(1,1) NOT NULL CONSTRAINT PK_Exams PRIMARY KEY,
        CourseName   NVARCHAR(150)  NOT NULL,
        ExamType     NVARCHAR(50)   NOT NULL CONSTRAINT DF_Exams_ExamType DEFAULT (N'Vize'),
        ExamDate     DATETIME2      NOT NULL,
        TargetScore  INT            NOT NULL CONSTRAINT DF_Exams_TargetScore DEFAULT (85),
        ActualScore  INT            NULL,
        Description  NVARCHAR(500)  NULL
    );
END
GO

-- 2. ÇALIŞMA PLANI TABLOSU (StudyPlans)
IF OBJECT_ID(N'dbo.StudyPlans', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StudyPlans (
        Id              INT            IDENTITY(1,1) NOT NULL CONSTRAINT PK_StudyPlans PRIMARY KEY,
        CourseName      NVARCHAR(150)  NOT NULL,
        TopicTitle      NVARCHAR(200)  NOT NULL,
        Priority        NVARCHAR(50)   NOT NULL CONSTRAINT DF_StudyPlans_Priority DEFAULT (N'Orta'),
        PlannedHours    INT            NOT NULL CONSTRAINT DF_StudyPlans_PlannedHours DEFAULT (3),
        CompletedHours  INT            NOT NULL CONSTRAINT DF_StudyPlans_CompletedHours DEFAULT (0),
        IsCompleted     BIT            NOT NULL CONSTRAINT DF_StudyPlans_IsCompleted DEFAULT (0)
    );
END
GO

-- 3. MEVCUT JSON VERİLERİNİN AKTARILMASI (Sadece tablolar boşsa eklenir)
IF NOT EXISTS (SELECT 1 FROM dbo.Exams)
BEGIN
    INSERT INTO dbo.Exams (CourseName, ExamType, ExamDate, TargetScore, ActualScore, Description)
    VALUES
        (N'Web Programlama (Vize 1)', N'Vize',  '2026-10-10T10:00:00', 85, NULL, N'Sınav tamamlandı, not girişi bekleniyor'),
        (N'Veri Tabanı (Quiz 1)',     N'Quiz',  '2026-10-05T14:30:00', 80, 89,   N'SQL Sorguları Değerlendirildi'),
        (N'Algoritmalar (Final)',     N'Final', '2026-10-25T11:00:00', 85, NULL, N'Graf Yapıları ve Ağaç Gezinme'),
        (N'Web Programlama',          N'Vize',  '2026-11-12T10:00:00', 90, NULL, N'MVC Mimarisi, ViewComponent, PartialView ve HtmlHelpers');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.StudyPlans)
BEGIN
    INSERT INTO dbo.StudyPlans (CourseName, TopicTitle, Priority, PlannedHours, CompletedHours, IsCompleted)
    VALUES
        (N'Web Programlama', N'MVC Mimarisi ve Controller',        N'Orta', 4, 4, 1),
        (N'Web Programlama', N'Razor Syntax ve @foreach',          N'Orta', 3, 3, 1),
        (N'Veri Tabanı',     N'SQL Sorguları ve Normalizasyon',    N'Orta', 5, 4, 0),
        (N'Algoritmalar',    N'Sıralama ve Arama Algoritmaları',   N'Orta', 4, 2, 0),
        (N'İngilizce I',     N'UNIT 9',                            N'Orta', 4, 0, 0);
END
GO

-- ============================================================================
-- ELLE VERİ EKLEME ÖRNEK KODLARI (SSMS New Query ekranında çalıştırabilirsiniz)
-- ============================================================================
/*
-- Örnek 1: Exams tablosuna yeni sınav ekleme
USE [OCSTS];
INSERT INTO dbo.Exams (CourseName, ExamType, ExamDate, TargetScore, ActualScore, Description)
VALUES (N'Yazılım Mühendisliği', N'Final', '2026-12-25 10:30:00', 90, NULL, N'UML Diyagramları ve Test Süreçleri');

-- Örnek 2: StudyPlans tablosuna yeni çalışma konusu ekleme
USE [OCSTS];
INSERT INTO dbo.StudyPlans (CourseName, TopicTitle, Priority, PlannedHours, CompletedHours, IsCompleted)
VALUES (N'Veri Tabanı', N'Entity Framework Core ve MSSQL', N'Yüksek', 5, 1, 0);

-- Örnek 3: Eklenen kayıtları listeleme
SELECT * FROM dbo.Exams;
SELECT * FROM dbo.StudyPlans;
*/
