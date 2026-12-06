namespace BuildMart
{
    /// <summary>
    /// Настройки приложения: имя базы данных и заголовок системы.
    /// </summary>
    public static class Config
    {
        /// <summary>Имя базы данных на сервере.</summary>
        public const string DbName = "BuildMartDB";

        /// <summary>Название информационной системы.</summary>
        public const string AppTitle = "ИС «Продажа строительных материалов»";

        /// <summary>Строка подключения к SQL Server (Windows-аутентификация).</summary>
        public static string ConnectionString =>
            @"Server=.\SQLEXPRESS;Database=" + DbName +
            ";Integrated Security=True;TrustServerCertificate=True";
    }
}
