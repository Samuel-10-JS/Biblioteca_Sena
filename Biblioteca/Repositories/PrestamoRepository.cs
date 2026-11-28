using System;
using System.Collections.Generic;
using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.Data.Sqlite;

namespace Biblioteca.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly Database _database;
        private readonly ILibroRepository _libroRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public PrestamoRepository(Database database, ILibroRepository libroRepository, IUsuarioRepository usuarioRepository)
        {
            _database = database;
            _libroRepository = libroRepository;
            _usuarioRepository = usuarioRepository;
        }

        public long Crear(Prestamo prestamo)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
                VALUES (@libroId, @usuarioId, @fechaPrestamo, @fechaLimite, @fechaDevolucion, @estado)
                RETURNING id";
            command.Parameters.AddWithValue("@libroId", prestamo.LibroId);
            command.Parameters.AddWithValue("@usuarioId", prestamo.UsuarioId);
            command.Parameters.AddWithValue("@fechaPrestamo", prestamo.FechaPrestamo.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@fechaLimite", prestamo.FechaLimite.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@fechaDevolucion", prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("yyyy-MM-dd HH:mm:ss") : (object)DBNull.Value);
            command.Parameters.AddWithValue("@estado", prestamo.Estado.ToString());
            var result = command.ExecuteScalar();
            return Convert.ToInt64(result);
        }

        public IReadOnlyList<Prestamo> ObtenerTodos()
        {
            var prestamos = new List<Prestamo>();
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado FROM prestamos";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                prestamos.Add(MapearPrestamo(reader));
            }
            return prestamos;
        }

        public Prestamo? ObtenerPorId(long id)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado FROM prestamos WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapearPrestamo(reader);
            }
            return null;
        }

        public IReadOnlyList<Prestamo> ObtenerActivos()
        {
            var prestamos = new List<Prestamo>();
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado FROM prestamos WHERE estado = 'Activo'";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                prestamos.Add(MapearPrestamo(reader));
            }
            return prestamos;
        }

        public IReadOnlyList<Prestamo> ObtenerDevueltos()
        {
            var prestamos = new List<Prestamo>();
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado FROM prestamos WHERE estado = 'Devuelto'";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                prestamos.Add(MapearPrestamo(reader));
            }
            return prestamos;
        }

        public IReadOnlyList<Prestamo> ObtenerVencidos()
        {
            var prestamos = new List<Prestamo>();
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado FROM prestamos WHERE estado = 'Activo'";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var prestamo = MapearPrestamo(reader);
                if (prestamo.EstaVencido())
                {
                    prestamos.Add(prestamo);
                }
            }
            return prestamos;
        }

        public bool Actualizar(Prestamo prestamo)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE prestamos
                SET libro_id = @libroId, usuario_id = @usuarioId, fecha_prestamo = @fechaPrestamo,
                    fecha_limite = @fechaLimite, fecha_devolucion = @fechaDevolucion, estado = @estado
                WHERE id = @id";
            command.Parameters.AddWithValue("@id", prestamo.Id);
            command.Parameters.AddWithValue("@libroId", prestamo.LibroId);
            command.Parameters.AddWithValue("@usuarioId", prestamo.UsuarioId);
            command.Parameters.AddWithValue("@fechaPrestamo", prestamo.FechaPrestamo.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@fechaLimite", prestamo.FechaLimite.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@fechaDevolucion", prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("yyyy-MM-dd HH:mm:ss") : (object)DBNull.Value);
            command.Parameters.AddWithValue("@estado", prestamo.Estado.ToString());
            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM prestamos WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public int ContarActivos()
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM prestamos WHERE estado = 'Activo'";
            var result = command.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public double ObtenerPromedioDiasPrestamo()
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado FROM prestamos";
            using var reader = command.ExecuteReader();
            var prestamos = new List<Prestamo>();
            while (reader.Read())
            {
                prestamos.Add(MapearPrestamo(reader));
            }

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

        private static Prestamo MapearPrestamo(SqliteDataReader reader)
        {
            var libroId = reader.GetInt64(1);
            var usuarioId = reader.GetInt64(2);
            var fechaPrestamo = DateTime.Parse(reader.GetString(3));
            var fechaLimite = DateTime.Parse(reader.GetString(4));
            DateTime? fechaDevolucion = null;
            if (!reader.IsDBNull(5))
            {
                fechaDevolucion = DateTime.Parse(reader.GetString(5));
            }
            var estado = Enum.Parse<EstadoPrestamo>(reader.GetString(6));

            return new Prestamo
            {
                Id = reader.GetInt64(0),
                LibroId = libroId,
                UsuarioId = usuarioId,
                FechaPrestamo = fechaPrestamo,
                FechaLimite = fechaLimite,
                FechaDevolucion = fechaDevolucion,
                Estado = estado,
                LibroPrestado = new Libro { Id = libroId },
                UsuarioPrestamo = new Usuario { Id = usuarioId }
            };
        }
    }
}
