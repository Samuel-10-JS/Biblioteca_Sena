using System;
using System.Collections.Generic;
using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.Data.Sqlite;

namespace Biblioteca.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        private readonly Database _database;

        public LibroRepository(Database database)
        {
            _database = database;
        }

        public long Crear(Libro libro)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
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
            var result = command.ExecuteScalar();
            return Convert.ToInt64(result);
        }

        public IReadOnlyList<Libro> ObtenerTodos()
        {
            var libros = new List<Libro>();
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT id, isbn, titulo, autor, anio, categoria, disponible FROM libros";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                libros.Add(MapearLibro(reader));
            }
            return libros;
        }

        public Libro? ObtenerPorId(long id)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT id, isbn, titulo, autor, anio, categoria, disponible FROM libros WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapearLibro(reader);
            }
            return null;
        }

        public bool Actualizar(Libro libro)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE libros
                SET isbn = @isbn, titulo = @titulo, autor = @autor, anio = @anio, categoria = @categoria, disponible = @disponible
                WHERE id = @id";
            command.Parameters.AddWithValue("@id", libro.Id);
            command.Parameters.AddWithValue("@isbn", libro.Isbn);
            command.Parameters.AddWithValue("@titulo", libro.Titulo);
            command.Parameters.AddWithValue("@autor", libro.Autor);
            command.Parameters.AddWithValue("@anio", libro.Anio);
            command.Parameters.AddWithValue("@categoria", libro.Categoria);
            command.Parameters.AddWithValue("@disponible", libro.Disponible ? 1 : 0);
            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM libros WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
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
