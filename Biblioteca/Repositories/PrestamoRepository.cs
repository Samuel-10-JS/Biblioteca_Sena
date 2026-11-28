using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Biblioteca.Models;

namespace Biblioteca.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private const string SelectPrestamos = @"
            SELECT p.Id, p.FechaPrestamo, p.FechaDevolucion, p.Estado,
                   l.Id, l.Titulo, l.Autor, l.Anio, l.Categoria, l.Disponible,
                   u.Documento, u.Nombre, u.Email, u.Telefono, u.Activo
            FROM Prestamos p
            INNER JOIN Libros l ON l.Id = p.LibroId
            INNER JOIN Usuarios u ON u.Documento = p.UsuarioDocumento";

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
            command.CommandText = SelectPrestamos + " WHERE p.Id = @id";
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
            return QueryPrestamos(SelectPrestamos);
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
            return QueryPrestamos(SelectPrestamos + " WHERE p.Estado = @estado", ("@estado", EstadoPrestamo.Activo.ToString()));
        }

        public List<Prestamo> GetDevueltos()
        {
            return QueryPrestamos(SelectPrestamos + " WHERE p.Estado = @estado", ("@estado", EstadoPrestamo.Devuelto.ToString()));
        }

        public List<Prestamo> GetVencidos()
        {
            var vencidos = new List<Prestamo>();
            foreach (Prestamo prestamo in GetActivos())
            {
                if (prestamo.EstaVencido())
                {
                    vencidos.Add(prestamo);
                }
            }
            return vencidos;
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

        private static List<Prestamo> QueryPrestamos(string sql, params (string Nombre, object Valor)[] parametros)
        {
            var prestamos = new List<Prestamo>();
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = sql;
            foreach (var parametro in parametros)
            {
                command.Parameters.AddWithValue(parametro.Nombre, parametro.Valor);
            }

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                prestamos.Add(MapFromReader(reader));
            }
            return prestamos;
        }

        private static Prestamo MapFromReader(SqliteDataReader reader)
        {
            var libro = new Libro
            {
                Id = long.TryParse(reader.GetString(4), out long libroId) ? libroId : 0,
                Titulo = reader.GetString(5),
                Autor = reader.GetString(6),
                Anio = reader.GetInt32(7),
                Categoria = reader.GetString(8),
                Disponible = reader.GetInt32(9) == 1
            };
            var usuario = new Usuario
            {
                Documento = reader.GetString(10),
                Nombre = reader.GetString(11),
                Email = reader.GetString(12),
                Telefono = reader.GetString(13),
                Activo = reader.GetInt32(14) == 1
            };
            var estado = Enum.Parse<EstadoPrestamo>(reader.GetString(3));
            var fechaPrestamo = DateTime.Parse(reader.GetString(1));
            DateTime? fechaDevolucion = null;
            if (!reader.IsDBNull(2))
            {
                fechaDevolucion = DateTime.Parse(reader.GetString(2));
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
