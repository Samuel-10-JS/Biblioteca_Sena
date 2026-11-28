using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using Biblioteca.Data;
using Biblioteca.Models;

namespace Biblioteca.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private const string SelectPrestamos = @"
            SELECT p.id, p.fecha_prestamo, p.fecha_limite, p.fecha_devolucion, p.estado,
                   l.id, l.isbn, l.titulo, l.autor, l.anio, l.categoria, l.disponible,
                   u.id, u.documento, u.nombre, u.email, u.telefono, u.activo
            FROM prestamos p
            INNER JOIN libros l ON l.id = p.libro_id
            INNER JOIN usuarios u ON u.id = p.usuario_id";

        private readonly Database database;

        public PrestamoRepository(Database database)
        {
            this.database = database;
        }

        public long Crear(Prestamo prestamo)
        {
            using var connection = database.GetConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = @"
                    INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
                    VALUES (@libroId, @usuarioId, @fechaPrestamo, @fechaLimite, @fechaDevolucion, @estado)
                    RETURNING id";
                command.Parameters.AddWithValue("@libroId", prestamo.LibroId);
                command.Parameters.AddWithValue("@usuarioId", prestamo.UsuarioId);
                command.Parameters.AddWithValue("@fechaPrestamo", prestamo.FechaPrestamo.ToString("s", CultureInfo.InvariantCulture));
                command.Parameters.AddWithValue("@fechaLimite", prestamo.FechaLimite.ToString("s", CultureInfo.InvariantCulture));
                command.Parameters.AddWithValue("@fechaDevolucion", prestamo.FechaDevolucion.HasValue
                    ? prestamo.FechaDevolucion.Value.ToString("s", CultureInfo.InvariantCulture)
                    : (object)DBNull.Value);
                command.Parameters.AddWithValue("@estado", prestamo.Estado.ToString());

                object? resultado = command.ExecuteScalar();
                prestamo.Id = resultado != null ? Convert.ToInt64(resultado) : 0;

                using var actualizarLibro = connection.CreateCommand();
                actualizarLibro.Transaction = transaction;
                actualizarLibro.CommandText = "UPDATE libros SET disponible = 0 WHERE id = @libroId";
                actualizarLibro.Parameters.AddWithValue("@libroId", prestamo.LibroId);
                actualizarLibro.ExecuteNonQuery();

                transaction.Commit();
                return prestamo.Id;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool RegistrarDevolucion(long id, DateTime fechaDevolucion)
        {
            using var connection = database.GetConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                using var actualizarPrestamo = connection.CreateCommand();
                actualizarPrestamo.Transaction = transaction;
                actualizarPrestamo.CommandText = @"
                    UPDATE prestamos
                    SET fecha_devolucion = @fechaDevolucion, estado = @estado
                    WHERE id = @id";
                actualizarPrestamo.Parameters.AddWithValue("@id", id);
                actualizarPrestamo.Parameters.AddWithValue("@estado", EstadoPrestamo.Devuelto.ToString());
                actualizarPrestamo.Parameters.AddWithValue("@fechaDevolucion", fechaDevolucion.ToString("s", CultureInfo.InvariantCulture));
                bool actualizado = actualizarPrestamo.ExecuteNonQuery() > 0;

                using var liberarLibro = connection.CreateCommand();
                liberarLibro.Transaction = transaction;
                liberarLibro.CommandText = @"
                    UPDATE libros
                    SET disponible = 1
                    WHERE id = (SELECT libro_id FROM prestamos WHERE id = @id)";
                liberarLibro.Parameters.AddWithValue("@id", id);
                liberarLibro.ExecuteNonQuery();

                transaction.Commit();
                return actualizado;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public IReadOnlyList<Prestamo> ObtenerTodos()
        {
            return Consultar(SelectPrestamos + " ORDER BY p.id");
        }

        public Prestamo? ObtenerPorId(long id)
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = SelectPrestamos + " WHERE p.id = @id";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearPrestamo(reader) : null;
        }

        public bool Actualizar(Prestamo prestamo)
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE prestamos
                SET libro_id = @libroId, usuario_id = @usuarioId, fecha_prestamo = @fechaPrestamo,
                    fecha_limite = @fechaLimite, fecha_devolucion = @fechaDevolucion, estado = @estado
                WHERE id = @id";
            command.Parameters.AddWithValue("@id", prestamo.Id);
            command.Parameters.AddWithValue("@libroId", prestamo.LibroId);
            command.Parameters.AddWithValue("@usuarioId", prestamo.UsuarioId);
            command.Parameters.AddWithValue("@fechaPrestamo", prestamo.FechaPrestamo.ToString("s", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("@fechaLimite", prestamo.FechaLimite.ToString("s", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("@fechaDevolucion", prestamo.FechaDevolucion.HasValue
                ? prestamo.FechaDevolucion.Value.ToString("s", CultureInfo.InvariantCulture)
                : (object)DBNull.Value);
            command.Parameters.AddWithValue("@estado", prestamo.Estado.ToString());
            return command.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = database.GetConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                using var consultar = connection.CreateCommand();
                consultar.Transaction = transaction;
                consultar.CommandText = "SELECT libro_id, estado FROM prestamos WHERE id = @id";
                consultar.Parameters.AddWithValue("@id", id);

                long libroId;
                string estado;
                using (var reader = consultar.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        transaction.Rollback();
                        return false;
                    }

                    libroId = reader.GetInt64(0);
                    estado = reader.GetString(1);
                }

                if (estado == EstadoPrestamo.Activo.ToString())
                {
                    using var liberarLibro = connection.CreateCommand();
                    liberarLibro.Transaction = transaction;
                    liberarLibro.CommandText = "UPDATE libros SET disponible = 1 WHERE id = @libroId";
                    liberarLibro.Parameters.AddWithValue("@libroId", libroId);
                    liberarLibro.ExecuteNonQuery();
                }

                using var eliminar = connection.CreateCommand();
                eliminar.Transaction = transaction;
                eliminar.CommandText = "DELETE FROM prestamos WHERE id = @id";
                eliminar.Parameters.AddWithValue("@id", id);
                eliminar.ExecuteNonQuery();

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public int Contar()
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM prestamos";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public int ContarActivos()
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM prestamos WHERE estado = 'Activo'";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private List<Prestamo> Consultar(string sql)
        {
            var prestamos = new List<Prestamo>();
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                prestamos.Add(MapearPrestamo(reader));
            }
            return prestamos;
        }

        private static Prestamo MapearPrestamo(SqliteDataReader reader)
        {
            var libro = new Libro
            {
                Id = reader.GetInt64(5),
                Isbn = reader.GetString(6),
                Titulo = reader.GetString(7),
                Autor = reader.GetString(8),
                Anio = reader.GetInt32(9),
                Categoria = reader.GetString(10),
                Disponible = reader.GetInt32(11) == 1
            };

            var usuario = new Usuario
            {
                Id = reader.GetInt64(12),
                Documento = reader.GetString(13),
                Nombre = reader.GetString(14),
                Email = reader.GetString(15),
                Telefono = reader.GetString(16),
                Activo = reader.GetInt32(17) == 1
            };

            DateTime? fechaDevolucion = reader.IsDBNull(3)
                ? null
                : DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture);

            return new Prestamo
            {
                Id = reader.GetInt64(0),
                FechaPrestamo = DateTime.Parse(reader.GetString(1), CultureInfo.InvariantCulture),
                FechaLimite = DateTime.Parse(reader.GetString(2), CultureInfo.InvariantCulture),
                FechaDevolucion = fechaDevolucion,
                Estado = Enum.Parse<EstadoPrestamo>(reader.GetString(4)),
                LibroId = libro.Id,
                UsuarioId = usuario.Id,
                LibroPrestado = libro,
                UsuarioPrestamo = usuario
            };
        }
    }
}
