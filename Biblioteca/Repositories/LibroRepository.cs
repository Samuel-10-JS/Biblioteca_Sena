using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Biblioteca.Data;
using Biblioteca.Exceptions;
using Biblioteca.Models;

namespace Biblioteca.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        private const string Columnas = "id, isbn, titulo, autor, anio, categoria, disponible";
        private readonly Database database;

        public LibroRepository(Database database)
        {
            this.database = database;
        }

        public long Crear(Libro libro)
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO libros (isbn, titulo, autor, anio, categoria, disponible)
                VALUES (@isbn, @titulo, @autor, @anio, @categoria, @disponible)
                RETURNING id";
            command.Parameters.AddWithValue("@isbn", libro.Isbn);
            command.Parameters.AddWithValue("@titulo", libro.Titulo);
            command.Parameters.AddWithValue("@autor", libro.Autor);
            command.Parameters.AddWithValue("@anio", libro.Anio);
            command.Parameters.AddWithValue("@categoria", libro.Categoria);
            command.Parameters.AddWithValue("@disponible", libro.Disponible ? 1 : 0);

            try
            {
                object? resultado = command.ExecuteScalar();
                libro.Id = resultado != null ? Convert.ToInt64(resultado) : 0;
                return libro.Id;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new DatoDuplicadoException($"Ya existe un libro registrado con el ISBN '{libro.Isbn}'.");
            }
        }

        public IReadOnlyList<Libro> ObtenerTodos()
        {
            var libros = new List<Libro>();
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {Columnas} FROM libros ORDER BY id";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                libros.Add(MapearLibro(reader));
            }
            return libros;
        }

        public Libro? ObtenerPorId(long id)
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {Columnas} FROM libros WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearLibro(reader) : null;
        }

        public Libro? ObtenerPorIsbn(string isbn)
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {Columnas} FROM libros WHERE isbn = @isbn";
            command.Parameters.AddWithValue("@isbn", isbn);
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearLibro(reader) : null;
        }

        public bool Actualizar(Libro libro)
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE libros
                SET isbn = @isbn, titulo = @titulo, autor = @autor, anio = @anio,
                    categoria = @categoria, disponible = @disponible
                WHERE id = @id";
            command.Parameters.AddWithValue("@id", libro.Id);
            command.Parameters.AddWithValue("@isbn", libro.Isbn);
            command.Parameters.AddWithValue("@titulo", libro.Titulo);
            command.Parameters.AddWithValue("@autor", libro.Autor);
            command.Parameters.AddWithValue("@anio", libro.Anio);
            command.Parameters.AddWithValue("@categoria", libro.Categoria);
            command.Parameters.AddWithValue("@disponible", libro.Disponible ? 1 : 0);

            try
            {
                return command.ExecuteNonQuery() > 0;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new DatoDuplicadoException($"Ya existe otro libro registrado con el ISBN '{libro.Isbn}'.");
            }
        }

        public bool Eliminar(long id)
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM libros WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }

        public int Contar()
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM libros";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public int ContarDisponibles()
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM libros WHERE disponible = 1";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static Libro MapearLibro(SqliteDataReader reader)
        {
            return new Libro
            {
                Id = reader.GetInt64(0),
                Isbn = reader.GetString(1),
                Titulo = reader.GetString(2),
                Autor = reader.GetString(3),
                Anio = reader.GetInt32(4),
                Categoria = reader.GetString(5),
                Disponible = reader.GetInt32(6) == 1
            };
        }
    }
}
