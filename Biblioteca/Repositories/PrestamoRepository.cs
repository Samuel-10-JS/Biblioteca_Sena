using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Biblioteca.Models;

namespace Biblioteca.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        public void Add(Prestamo prestamo)
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Prestamos (Id, LibroId, UsuarioDocumento, FechaPrestamo, FechaDevolucion, Estado)
                VALUES (@id, @libroId, @usuarioDocumento, @fechaPrestamo, @fechaDevolucion, @estado)";
            command.Parameters.AddWithValue("@id", prestamo.Id);
            command.Parameters.AddWithValue("@libroId", prestamo.LibroPrestado.Id);
            command.Parameters.AddWithValue("@usuarioDocumento", prestamo.UsuarioPrestamo.Documento);
            command.Parameters.AddWithValue("@fechaPrestamo", prestamo.FechaPrestamo.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@fechaDevolucion", prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("yyyy-MM-dd HH:mm:ss") : (object)DBNull.Value);
            command.Parameters.AddWithValue("@estado", prestamo.Estado.ToString());
            command.ExecuteNonQuery();
        }

        public Prestamo? GetById(string id)
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, LibroId, UsuarioDocumento, FechaPrestamo, FechaDevolucion, Estado FROM Prestamos WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapFromReader(reader);
            }
            return null;
        }

        public List<Prestamo> GetAll()
        {
            var prestamos = new List<Prestamo>();
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, LibroId, UsuarioDocumento, FechaPrestamo, FechaDevolucion, Estado FROM Prestamos";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                prestamos.Add(MapFromReader(reader));
            }
            return prestamos;
        }

        public void Update(Prestamo prestamo)
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Prestamos
                SET LibroId = @libroId, UsuarioDocumento = @usuarioDocumento, FechaPrestamo = @fechaPrestamo,
                    FechaDevolucion = @fechaDevolucion, Estado = @estado
                WHERE Id = @id";
            command.Parameters.AddWithValue("@id", prestamo.Id);
            command.Parameters.AddWithValue("@libroId", prestamo.LibroPrestado.Id);
            command.Parameters.AddWithValue("@usuarioDocumento", prestamo.UsuarioPrestamo.Documento);
            command.Parameters.AddWithValue("@fechaPrestamo", prestamo.FechaPrestamo.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@fechaDevolucion", prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("yyyy-MM-dd HH:mm:ss") : (object)DBNull.Value);
            command.Parameters.AddWithValue("@estado", prestamo.Estado.ToString());
            command.ExecuteNonQuery();
        }

        public bool Delete(string id)
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Prestamos WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public List<Prestamo> GetActivos()
        {
            var prestamos = new List<Prestamo>();
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, LibroId, UsuarioDocumento, FechaPrestamo, FechaDevolucion, Estado FROM Prestamos WHERE Estado = 'Activo'";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                prestamos.Add(MapFromReader(reader));
            }
            return prestamos;
        }

        public List<Prestamo> GetDevueltos()
        {
            var prestamos = new List<Prestamo>();
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, LibroId, UsuarioDocumento, FechaPrestamo, FechaDevolucion, Estado FROM Prestamos WHERE Estado = 'Devuelto'";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                prestamos.Add(MapFromReader(reader));
            }
            return prestamos;
        }

        public List<Prestamo> GetVencidos()
        {
            var prestamos = new List<Prestamo>();
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, LibroId, UsuarioDocumento, FechaPrestamo, FechaDevolucion, Estado FROM Prestamos WHERE Estado = 'Activo'";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var prestamo = MapFromReader(reader);
                if (prestamo.EstaVencido())
                {
                    prestamos.Add(prestamo);
                }
            }
            return prestamos;
        }

        public int Count()
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Prestamos";
            var result = command.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public double ObtenerPromedioDiasPrestamo()
        {
            var prestamos = GetAll();
            if (prestamos.Count == 0)
            {
                return 0.0;
            }

            int sumaDias = 0;
            foreach (var p in prestamos)
            {
                sumaDias += p.DiasTranscurridos();
            }
            return (double)sumaDias / prestamos.Count;
        }

        private static Prestamo MapFromReader(SqliteDataReader reader)
        {
            var libro = new Libro
            {
                Id = reader.GetString(1),
                Titulo = "Libro " + reader.GetString(1),
                Autor = "Autor",
                Anio = 2026,
                Categoria = "General",
                Disponible = true
            };
            var usuario = new Usuario
            {
                Documento = reader.GetString(2),
                Nombre = "Usuario " + reader.GetString(2),
                Email = "user@mail.com",
                Telefono = "3000000000",
                Activo = true
            };
            var estado = Enum.Parse<EstadoPrestamo>(reader.GetString(5));
            var fechaPrestamo = DateTime.Parse(reader.GetString(3));
            DateTime? fechaDevolucion = null;
            if (!reader.IsDBNull(4))
            {
                fechaDevolucion = DateTime.Parse(reader.GetString(4));
            }

            return new Prestamo
            {
                Id = reader.GetString(0),
                LibroPrestado = libro,
                UsuarioPrestamo = usuario,
                FechaPrestamo = fechaPrestamo,
                FechaDevolucion = fechaDevolucion,
                Estado = estado
            };
        }
    }
}
