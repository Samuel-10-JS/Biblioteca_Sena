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

        public void Initialize()
        {
            using var connection = GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS libros (
                    id INTEGER PRIMARY KEY,
                    isbn TEXT NOT NULL UNIQUE,
                    titulo TEXT NOT NULL CHECK(length(trim(titulo)) > 0),
                    autor TEXT NOT NULL CHECK(length(trim(autor)) > 0),
                    anio INTEGER NOT NULL CHECK(anio > 0),
                    categoria TEXT NOT NULL DEFAULT '',
                    disponible INTEGER NOT NULL DEFAULT 1 CHECK(disponible IN (0, 1))
                ) STRICT;

                CREATE TABLE IF NOT EXISTS usuarios (
                    id INTEGER PRIMARY KEY,
                    documento TEXT NOT NULL UNIQUE CHECK(length(trim(documento)) > 0),
                    nombre TEXT NOT NULL CHECK(length(trim(nombre)) > 0),
                    email TEXT NOT NULL DEFAULT '',
                    telefono TEXT NOT NULL DEFAULT '',
                    activo INTEGER NOT NULL DEFAULT 1 CHECK(activo IN (0, 1))
                ) STRICT;

                CREATE TABLE IF NOT EXISTS prestamos (
                    id INTEGER PRIMARY KEY,
                    libro_id INTEGER NOT NULL,
                    usuario_id INTEGER NOT NULL,
                    fecha_prestamo TEXT NOT NULL,
                    fecha_limite TEXT NOT NULL,
                    fecha_devolucion TEXT,
                    estado TEXT NOT NULL DEFAULT 'Activo' CHECK(estado IN ('Activo', 'Devuelto', 'Vencido')),
                    FOREIGN KEY (libro_id) REFERENCES libros(id),
                    FOREIGN KEY (usuario_id) REFERENCES usuarios(id)
                ) STRICT;";
            command.ExecuteNonQuery();
        }
    }
}
