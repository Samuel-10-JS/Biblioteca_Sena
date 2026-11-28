using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Biblioteca.Data
{
    public class Database
    {
        private readonly string rutaArchivo;
        private readonly string connectionString;

        public Database(string? rutaArchivo = null)
        {
            this.rutaArchivo = rutaArchivo ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Biblioteca_Sena",
                "biblioteca.db");

            string? carpeta = Path.GetDirectoryName(Path.GetFullPath(this.rutaArchivo));
            if (!string.IsNullOrEmpty(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = this.rutaArchivo,
                Mode = SqliteOpenMode.ReadWriteCreate,
                ForeignKeys = true
            }.ToString();
        }

        public string RutaArchivo => rutaArchivo;

        public SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }
    }
}
