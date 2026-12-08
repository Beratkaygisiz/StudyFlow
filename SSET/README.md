# OCSTS — Öğrenci Çalışma ve Sınav Takip Sistemi
> **Tek bir yerden planla, takip et, düzenle.**  
> Üniversite öğrencilerinin dağınık ders, sınav tarihi, hedef puan ve çalışma süresi bilgilerini tek bir merkezde yönetmesini sağlayan **ASP.NET Core MVC (.NET 10.0) + MSSQL + Entity Framework Core** web uygulaması.

---

## 📌 Proje Genel Bilgileri
- **Proje Adı:** OCSTS (Öğrenci Çalışma ve Sınav Takip Sistemi)
- **Mimari:** ASP.NET Core MVC (Model • View • Controller + ViewComponent + PartialView + HtmlHelpers + EF Core)
- **Platform:** .NET 10.0 (`net10.0`)
- **Tasarım:** Bootstrap 5.3 + Bootstrap Icons + Plus Jakarta Sans + Değişken Tabanlı Modern CSS (`site.css`, Açık & Koyu Mod)
- **Veri Saklama Yöntemi:** Microsoft SQL Server (`(localdb)\OCSTS` -> `OCSTS` veritabanı) + Entity Framework Core 10 (`OcstsDbContext`)
- **Proje Konumu:** `C:\Users\ARDA\source\repos\SSET`
- **Solution Dosyası:** `OCSTS.slnx` / `SSET.slnx`

---

# 🔷 KISIM 1 — Temel MVC İskeleti ve Akıllı Takip Özellikleri

### 1. Problem, İhtiyaç ve Projenin Amacı
- **Dağınık Bilgiler (01):** Sınav tarihleri ve konular defter, telefon ve mesajlar arasında dağınık kalır.
- **Takip Güçlüğü (02):** Hangi derse kaç saat çalışıldığı ve hangi konunun eksik kaldığı zamanla karışır.
- **Görünürlük Eksikliği (03):** Tamamlanan ve bekleyen çalışmalar tek bir yerde net biçimde görülemez.
- **Çözüm (OCSTS):** Sınavları tek listede toplamak, hedef not/tarih kaydetmek, çalışma süresi planlamak ve tamamlanan görevleri otomatik işaretlemek.

### 2. Temel Modüller ve Dinamik Özellikler
1. **Modül 01 — Sınav Yönetimi (`ExamController`):**
   - Sınav tarihi geçmişse (`exam.ExamDate < DateTime.Now`) ve henüz not girilmemişse tabloda **"Sınav Notu Gir"** butonu belirir.
   - Açılan pencereden girilen gerçek not `ExamController.UpdateScore` ile MSSQL `Exams` tablosuna kaydedilir ve hedef not ile karşılaştırılır.
2. **Modül 02 — Çalışma Planı (`StudyPlanController`):**
   - Her konu için hedeflenen saat (`PlannedHours`) ve çalışılan saat (`CompletedHours`) tutulur.
   - `plan.IsCompleted = plan.CompletedHours >= plan.PlannedHours;` kontrolü ile çalışılan süre hedefe ulaştığında durum otomatik olarak **"Tamamlandı"** rozetine dönüşür.
3. **Kalıcı Veri Saklama:**
   - Başlangıçta geçici JSON dosyalarında tutulan tüm kayıtlar, **Kısım 3** ile birlikte **MSSQL (`OCSTS`) veritabanına** taşınmıştır. Uygulama kapatılıp yeniden açılsa dahi tüm kayıtlar SQL Server üzerinde kalıcı olarak korunur.

### 3. Kısım 1 Kavram Haritası

| Kavram | Ne İşe Yarar? | Bu Projede Nerede Kullanıldı? |
| :--- | :--- | :--- |
| **Model / Entity** | Uygulamanın veri yapılarını ve veritabanı tablolarını temsil eden C# sınıflarıdır. | `Models/Exam.cs`, `Models/StudyPlan.cs`, `Models/DashboardViewModel.cs`, `Models/AcademicSummaryViewModel.cs` |
| **Controller** | HTTP isteklerini karşılayan, veritabanı işlemlerini yöneten ve View döndüren sınıflardır. | `HomeController.cs`, `ExamController.cs`, `StudyPlanController.cs` |
| **View** | Razor motoru ile üretilen `.cshtml` kullanıcı arayüzleridir. | `Home/Index`, `Home/About`, `Exam/Index`, `Exam/Create`, `Exam/Edit`, `StudyPlan/Index`, `StudyPlan/Create`, `StudyPlan/Edit` |
| **Strongly Typed View** | View tepesinde `@model` tanımlanarak tip güvenli veri kullanılmasıdır. | Tüm listeleme, ekleme, güncelleme ve bileşen görünümlerinde |
| **Razor (`@foreach`, `@if`)** | C# döngü ve koşullarının HTML içinde dinamik çıktı üretmesidir. | Tablo satırları, kalan gün hesabı, ilerleme yüzdesi ve durum rozetlerinde |
| **Layout & Koyu Mod** | Ortak menü/altbilgi şablonu ve tema tercihinin (`localStorage`) saklanmasıdır. | `Views/Shared/_Layout.cshtml` ve `wwwroot/css/site.css` |

---

# 🚀 KISIM 2 — ViewComponent, PartialView, HtmlHelpers ve Modern Arayüz

### 1. ViewComponent Mimarisi (`AcademicSummaryViewComponent`)

- **Nedir ve Neden Kullanıldı?**  
  `ViewComponent`, `PartialView`'dan farklı olarak kendi bağımsız C# sınıfına ve `InvokeAsync()` iş mantığına sahip mini bir MVC bileşenidir. Ana sayfanın veya alt sayfaların Controller'larına ekstra hesaplama yükü bindirmeden doğrudan `OcstsDbContext` üzerinden MSSQL `Exams` ve `StudyPlans` tablolarını sorgular; yaklaşan sınav sayısını, not ortalamasını, toplam çalışma saatini ve genel tamamlanma yüzdesini hesaplar.
- **Kod Dosyaları:**
  - C# Sınıfı: `SSET/ViewComponents/AcademicSummaryViewComponent.cs`
  - Görünüm Dosyası: `SSET/Views/Shared/Components/AcademicSummary/Default.cshtml`
  - ViewModel: `SSET/Models/AcademicSummaryViewModel.cs`
- **Farklı Sayfalarda Uygun Senaryolarda Gösterimi (4 Farklı Sayfa):**

| Gösterildiği Sayfa | Çağrılma Kodu | Senaryo ve Gösterilen İçerik |
| :--- | :--- | :--- |
| **`Views/Home/Index.cshtml`** | `@await Component.InvokeAsync("AcademicSummary", new { mode = "full" })` | **Ana Gösterge Paneli:** Kayıtlı/yaklaşan sınav, sıradaki sınav, hedef/gerçek not ortalaması, tamamlanan konu ve çalışma saati ilerleme çubuğu. |
| **`Views/Exam/Index.cshtml`** | `@await Component.InvokeAsync("AcademicSummary", new { mode = "exams" })` | **Sınav Odaklı Özet:** Toplam sınav, yaklaşan sınav, not girişi bekleyen sınav ve ortalama hedef puan kartları. |
| **`Views/StudyPlan/Index.cshtml`** | `@await Component.InvokeAsync("AcademicSummary", new { mode = "study" })` | **Çalışma Odaklı Özet:** Tamamlanan/toplam konu sayısı, çalışılan/hedeflenen saat ve genel hedef ilerleme çubuğu. |
| **`Views/Home/About.cshtml`** | `@await Component.InvokeAsync("AcademicSummary", new { mode = "compact" })` | **Canlı Sistem Özeti:** Proje tanıtım sayfasında sistemdeki anlık kayıt ve ilerleme durumunu gösteren kompakt bilgi şeridi. |

---

### 2. PartialView Mimarisi (`_ExamCardPartial`, `_StudyPlanCardPartial`, `_AlertMessagePartial`)

| PartialView Dosyası | Aldığı Model | Gösterildiği Farklı Sayfalar ve Senaryolar |
| :--- | :--- | :--- |
| **`Views/Shared/_ExamCardPartial.cshtml`** | `@model OCSTS.Models.Exam` | 1. **`Home/Index.cshtml`:** Ana sayfadaki *"Sınav Takvimi ve Hedefler"* vitrininde.<br>2. **`Exam/Create.cshtml` & `Exam/Edit.cshtml`:** Sağ paneldeki mevcut sınav önizleme listesinde. |
| **`Views/Shared/_StudyPlanCardPartial.cshtml`** | `@model OCSTS.Models.StudyPlan` | 1. **`Home/Index.cshtml`:** Ana sayfadaki *"Çalışma Planı ve İlerleme"* vitrininde.<br>2. **`StudyPlan/Create.cshtml` & `StudyPlan/Edit.cshtml`:** Sağ paneldeki mevcut çalışma konuları önizlemesinde. |
| **`Views/Shared/_AlertMessagePartial.cshtml`** | `TempData["SuccessMessage"]` | **`Home/Index.cshtml`**, **`Exam/Index.cshtml`** ve **`StudyPlan/Index.cshtml`** sayfalarında ekleme, güncelleme ve silme bildirimleri için. |

---

### 3. HtmlHelpers ile Form Oluşturma ve Sayfalar Arası Doğrudan Veri Erişimi

Tüm veri giriş ve güncelleme formları (`Exam/Create`, `Exam/Edit`, `StudyPlan/Create`, `StudyPlan/Edit`, `Exam/Index` not giriş modalı ve `StudyPlan/Index` süre güncelleme formu) **`HtmlHelpers`** metotlarıyla (`Html.BeginForm`, `Html.AntiForgeryToken`, `Html.HiddenFor`, `Html.LabelFor`, `Html.TextBoxFor`, `Html.DropDownListFor`, `Html.TextAreaFor`, `Html.CheckBoxFor`) oluşturulmuştur.

---

# 🗄️ KISIM 3 — MSSQL Veritabanı (`OCSTS`), Entity Framework Core ve Güncelleme (Edit)

### 1. MSSQL Sunucu ve Bağlantı Bilgileri

Proje için **SQL Server Express LocalDB (SQL Server 2025)** üzerinde **`OCSTS`** adında özel bir sunucu örneği, **`OCSTS`** veritabanı ve SQL giriş hesabı oluşturulmuştur:

| Ayar | Değer |
| :--- | :--- |
| **Sunucu Adı (Server Name)** | `(localdb)\OCSTS` |
| **Kimlik Doğrulama (Authentication)** | SQL Server Authentication *(Windows Authentication da desteklenir)* |
| **Kullanıcı Adı (Login)** | `OCSTS` |
| **Şifre (Password)** | `Ruhi1234` |
| **Veritabanı Adı (Database)** | `OCSTS` |
| **Tablolar** | `dbo.Exams`, `dbo.StudyPlans` |

- **Bağlantı Cümlesi (`SSET/appsettings.json`):**
  ```json
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\OCSTS;Database=OCSTS;User Id=OCSTS;Password=Ruhi1234;TrustServerCertificate=True;MultipleActiveResultSets=True;"
  }
  ```

### 2. Veritabanı Tablo Şemaları

#### `dbo.Exams` (Sınavlar Tablosu)
| Sütun Adı | Veri Tipi | Zorunlu? | Varsayılan / Açıklama |
| :--- | :--- | :---: | :--- |
| `Id` | `INT IDENTITY(1,1)` | PK | Otomatik artar (elle verilmez) |
| `CourseName` | `NVARCHAR(150)` | Evet | Ders adı (Örn: `N'Web Programlama'`) |
| `ExamType` | `NVARCHAR(50)` | Evet | Varsayılan `N'Vize'` (`Vize`, `Final`, `Quiz`, `Proje / Ödev`) |
| `ExamDate` | `DATETIME2` | Evet | Sınav tarihi ve saati (`'YYYY-AA-GG SS:DD:00'`) |
| `TargetScore` | `INT` | Evet | Varsayılan `85` (0 - 100 arası hedef not) |
| `ActualScore` | `INT` | Hayır (`NULL`) | Sınav yapıldıysa alınan gerçek not, yapılmadıysa `NULL` |
| `Description` | `NVARCHAR(500)` | Hayır (`NULL`) | Kısa kapsam notu / açıklama |

#### `dbo.StudyPlans` (Çalışma Planı Tablosu)
| Sütun Adı | Veri Tipi | Zorunlu? | Varsayılan / Açıklama |
| :--- | :--- | :---: | :--- |
| `Id` | `INT IDENTITY(1,1)` | PK | Otomatik artar (elle verilmez) |
| `CourseName` | `NVARCHAR(150)` | Evet | Ders adı |
| `TopicTitle` | `NVARCHAR(200)` | Evet | Çalışılacak konu başlığı |
| `Priority` | `NVARCHAR(50)` | Evet | Varsayılan `N'Orta'` (`Yüksek`, `Orta`, `Düşük`) |
| `PlannedHours` | `INT` | Evet | Varsayılan `3` (hedeflenen çalışma süresi - saat) |
| `CompletedHours` | `INT` | Evet | Varsayılan `0` (çalışılan süre - saat) |
| `IsCompleted` | `BIT` | Evet | Varsayılan `0` (`0`: Devam ediyor, `1`: Tamamlandı) |

### 3. SSMS (SQL Server Management Studio) Üzerinden Elle Veri Ekleme Rehberi

1. **SSMS** programını açın ve aşağıdaki bilgilerle bağlanın:
   - **Server name:** `(localdb)\OCSTS`
   - **Authentication:** `SQL Server Authentication`
   - **Login:** `OCSTS`
   - **Password:** `Ruhi1234`
   - **Trust server certificate:** İşaretli (**✓**) olsun.
2. Üst menüden **New Query** butonuna tıklayın ve aşağıdaki hazır SQL kodlarını çalıştırın. Eklediğiniz kayıtlar web sayfasını yenilediğiniz anda (`F5`) doğrudan arayüzde görünür.

#### A) Sınav Takip Listesine (`dbo.Exams`) Elle Yeni Sınav Ekleme:
```sql
USE [OCSTS];
GO

INSERT INTO dbo.Exams (CourseName, ExamType, ExamDate, TargetScore, ActualScore, Description)
VALUES (
    N'Yazılım Mühendisliği',          -- Ders Adı (Türkçe karakterler için başına N koyun)
    N'Final',                          -- Sınav Türü: N'Vize', N'Final', N'Quiz', N'Proje / Ödev'
    '2026-12-25 10:30:00',             -- Sınav Tarihi ve Saati (YYYY-AA-GG SS:DD:00)
    90,                                -- Hedeflenen Not (0-100)
    NULL,                              -- Alınan Gerçek Not (Henüz girilmediyse NULL, girildiyse örn: 88)
    N'UML Diyagramları ve Test Süreçleri' -- Açıklama / Kapsam (Opsiyonel, NULL olabilir)
);
GO
```

#### B) Çalışma Planına (`dbo.StudyPlans`) Elle Yeni Konu Ekleme:
```sql
USE [OCSTS];
GO

INSERT INTO dbo.StudyPlans (CourseName, TopicTitle, Priority, PlannedHours, CompletedHours, IsCompleted)
VALUES (
    N'Veri Tabanı',                    -- Ders Adı
    N'Entity Framework Core ve MSSQL', -- Çalışılacak Konu Başlığı
    N'Yüksek',                         -- Öncelik: N'Yüksek', N'Orta', N'Düşük'
    5,                                 -- Hedeflenen Süre (Saat)
    2,                                 -- Şu Ana Kadar Çalışılan Süre (Saat)
    0                                  -- Tamamlandı mı? (0 = Devam Ediyor, 1 = Tamamlandı)
);
GO
```

#### C) Eklenen Kayıtları Kontrol Etme / Güncelleme / Silme:
```sql
USE [OCSTS];
SELECT * FROM dbo.Exams;
SELECT * FROM dbo.StudyPlans;

-- Örnek Güncelleme:
UPDATE dbo.Exams SET ActualScore = 92 WHERE Id = 1;

-- Örnek Silme:
DELETE FROM dbo.StudyPlans WHERE Id = 6;
```

> **Not:** Tüm tablo kurulum ve örnek sorgu kodları ayrıca proje içerisindeki `SSET/Database/OCSTS_Database.sql` dosyasında da saklanmaktadır.

### 4. Tablolara Eklenen Güncelleme (Edit) Özelliği
- **Sınav Yönetimi (`Exam/Index` -> `Exam/Edit/{id}`):** Her sınav satırının sağ tarafındaki **Güncelle** butonuyla ders adı, sınav türü, tarih, hedef/gerçek not ve kapsam bilgisi güncellenebilir.
- **Çalışma Planı (`StudyPlan/Index` -> `StudyPlan/Edit/{id}`):** Her konu satırının sağ tarafındaki **Güncelle** butonuyla ders adı, konu başlığı, öncelik, hedeflenen/çalışılan süre ve tamamlanma durumu güncellenebilir.

---

## 📁 Güncel Proje Dosya ve Dizin Mimarisi

```text
C:\Users\ARDA\source\repos\SSET\
│
├── OCSTS.slnx / SSET.slnx                           --> Visual Studio Çözüm Dosyaları
├── README.md                                        --> Proje Dokümantasyonu (Kısım 1 + 2 + 3 / MSSQL)
│
└── SSET\
    ├── OCSTS.csproj                                 --> ASP.NET Core MVC (.NET 10.0) + EF Core SqlServer
    ├── appsettings.json                             --> MSSQL Bağlantı Cümlesi ((localdb)\OCSTS)
    ├── README.md                                    --> Proje İçi Dokümantasyon Kopyası
    │
    ├── Data\                                        --> [MSSQL / EF CORE KATMANI]
    │   ├── OcstsDbContext.cs                        --> DbContext, Exams & StudyPlans tablo eşlemeleri
    │   └── DbInitializer.cs                         --> Otomatik tablo oluşturma ve başlangıç veri aktarımı
    │
    ├── Database\                                    --> [SQL KURULUM VE ELLE VERİ EKLEME SCRIPTI]
    │   └── OCSTS_Database.sql                       --> Veritabanı, tablo ve örnek INSERT sorguları
    │
    ├── Controllers\                                 --> KONTROLCÜLER (EF Core ile CRUD)
    │   ├── HomeController.cs                        --> Ana Sayfa (DashboardViewModel) ve Hakkında
    │   ├── ExamController.cs                        --> Index, Create, Edit, Delete, UpdateScore
    │   └── StudyPlanController.cs                   --> Index, Create, Edit, Delete, UpdateHours
    │
    ├── Models\                                      --> ENTITY & VIEWMODEL SINIFLARI
    │   ├── Exam.cs                                  --> dbo.Exams Entity sınıfı
    │   ├── StudyPlan.cs                             --> dbo.StudyPlans Entity sınıfı
    │   ├── DashboardViewModel.cs                    --> Ana Sayfa çapraz veri görünümü modeli
    │   ├── AcademicSummaryViewModel.cs              --> ViewComponent istatistik modeli
    │   └── ErrorViewModel.cs                        --> Hata Modeli
    │
    ├── ViewComponents\                              --> BAĞIMSIZ C# GÖRÜNÜM BİLEŞENLERİ
    │   └── AcademicSummaryViewComponent.cs          --> MSSQL'den canlı istatistik üreten ViewComponent
    │
    ├── Views\                                       --> KULLANICI ARAYÜZLERİ (RAZOR .cshtml)
    │   ├── Home\
    │   │   ├── Index.cshtml                         --> Hero, ViewComponent(full) ve PartialView vitrinleri
    │   │   └── About.cshtml                         --> Sunum Vizyonu, Mimari ve ViewComponent(compact)
    │   ├── Exam\
    │   │   ├── Index.cshtml                         --> Sınav Tablosu (Güncelle, Sil, Not Gir)
    │   │   ├── Create.cshtml                        --> HtmlHelpers Yeni Sınav Formu + _ExamCardPartial
    │   │   └── Edit.cshtml                          --> HtmlHelpers Sınav Güncelleme Formu
    │   ├── StudyPlan\
    │   │   ├── Index.cshtml                         --> Çalışma Tablosu (Süre Güncelle, Güncelle, Sil)
    │   │   ├── Create.cshtml                        --> HtmlHelpers Yeni Konu Formu + _StudyPlanCardPartial
    │   │   └── Edit.cshtml                          --> HtmlHelpers Konu Güncelleme Formu
    │   └── Shared\
    │       ├── _Layout.cshtml                       --> Modern Navbar, Hızlı Ekleme Linkleri, Koyu Mod, Footer
    │       ├── _ExamCardPartial.cshtml              --> Sınav Kartı PartialView
    │       ├── _StudyPlanCardPartial.cshtml         --> Çalışma Kartı PartialView
    │       ├── _AlertMessagePartial.cshtml          --> İşlem Geri Bildirim PartialView
    │       └── Components\AcademicSummary\Default.cshtml
    │
    ├── wwwroot\css\site.css                         --> Modern Değişken Tabanlı Açık/Koyu Mod Tasarımı
    └── Program.cs                                   --> DbContext kaydı, DbInitializer ve MVC rotası
```

---

## 🛠️ Projeyi Çalıştırma Adımları

1. **Visual Studio ile:**  
   `C:\Users\ARDA\source\repos\SSET\OCSTS.slnx` dosyasını açın ve **F5** / **Ctrl + F5** tuşuna basın.  
   *(Uygulama otomatik olarak `(localdb)\OCSTS` sunucusundaki `OCSTS` veritabanına bağlanır.)*
2. **Terminal ile:**  
   ```powershell
   cd C:\Users\ARDA\source\repos\SSET\SSET
   dotnet run
   ```
   Ardından tarayıcıda görüntülenen `http://localhost:...` adresini açın.
