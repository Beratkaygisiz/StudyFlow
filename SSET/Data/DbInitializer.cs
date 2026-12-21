namespace OCSTS.Data
{
    /// <summary>
    /// VERİTABANI NOTU (PostgreSQL):
    /// OCSTS veritabanı (ocsts_db), 7 normalize tablo, kısıtlar, indeksler, 5 fonksiyon,
    /// 3 stored procedure, 5 view ve 3 rol (ocsts_admin, ocsts_app, ocsts_viewer)
    /// "Database/OCSTS_PostgreSQL.sql" dosyası ile oluşturulur.
    /// Uygulama en az yetki (Least Privilege) gereği DDL yetkisi olmayan "ocsts_app" rolüyle çalışır.
    /// </summary>
    public static class DbInitializer
    {
        public static bool CanConnect(OcstsDbContext context)
        {
            return context.Database.CanConnect();
        }
    }
}
