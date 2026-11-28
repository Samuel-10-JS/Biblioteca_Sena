using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Biblioteca.Repositories
{
    public static class DbConnectionFactory
    {
        public static string DatabasePath { get; } = ResolveDatabasePath();

        public static SqliteConnection CreateConnection()
        {
            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = DatabasePath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                ForeignKeys = true
            };
            return new SqliteConnection(builder.ToString());
        }

        private static string ResolveDatabasePath()
        {
            string? customPath = Environment.GetEnvironmentVariable("BIBLIOTECA_DB_PATH");
            string dbPath = string.IsNullOrWhiteSpace(customPath)
                ? Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Biblioteca_Sena",
                    "biblioteca.db")
                : customPath;

            string? folder = Path.GetDirectoryName(Path.GetFullPath(dbPath));
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }
            return dbPath;
        }
    }
}
