using Microsoft.Data.Sqlite;

namespace Biblioteca.Repositories
{
    public class DatabaseInitializer
    {
        public static void Initialize()
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Libros (
                    Id TEXT PRIMARY KEY,
                    Titulo TEXT NOT NULL,
                    Autor TEXT NOT NULL,
                    Anio INTEGER NOT NULL,
                    Categoria TEXT NOT NULL,
                    Disponible INTEGER NOT NULL DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS Usuarios (
                    Documento TEXT PRIMARY KEY,
                    Nombre TEXT NOT NULL,
                    Email TEXT NOT NULL,
                    Telefono TEXT NOT NULL,
                    Activo INTEGER NOT NULL DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS Prestamos (
                    Id TEXT PRIMARY KEY,
                    LibroId TEXT NOT NULL,
                    UsuarioDocumento TEXT NOT NULL,
                    FechaPrestamo TEXT NOT NULL,
                    FechaDevolucion TEXT,
                    Estado TEXT NOT NULL DEFAULT 'Activo',
                    FOREIGN KEY (LibroId) REFERENCES Libros(Id),
                    FOREIGN KEY (UsuarioDocumento) REFERENCES Usuarios(Documento)
                );
            ";
            command.ExecuteNonQuery();
        }
    }
}
