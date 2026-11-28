using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Biblioteca.Models;

namespace Biblioteca.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        public void Add(Libro libro)
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Libros (Id, Titulo, Autor, Anio, Categoria, Disponible)
                VALUES (@id, @titulo, @autor, @anio, @categoria, @disponible)";
            command.Parameters.AddWithValue("@id", libro.Id);
            command.Parameters.AddWithValue("@titulo", libro.Titulo);
            command.Parameters.AddWithValue("@autor", libro.Autor);
            command.Parameters.AddWithValue("@anio", libro.Anio);
            command.Parameters.AddWithValue("@categoria", libro.Categoria);
            command.Parameters.AddWithValue("@disponible", libro.Disponible ? 1 : 0);
            command.ExecuteNonQuery();
        }

        public Libro? GetById(string id)
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Titulo, Autor, Anio, Categoria, Disponible FROM Libros WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapFromReader(reader);
            }
            return null;
        }

        public List<Libro> GetAll()
        {
            var libros = new List<Libro>();
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Titulo, Autor, Anio, Categoria, Disponible FROM Libros";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                libros.Add(MapFromReader(reader));
            }
            return libros;
        }

        public void Update(Libro libro)
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Libros
                SET Titulo = @titulo, Autor = @autor, Anio = @anio, Categoria = @categoria, Disponible = @disponible
                WHERE Id = @id";
            command.Parameters.AddWithValue("@id", libro.Id);
            command.Parameters.AddWithValue("@titulo", libro.Titulo);
            command.Parameters.AddWithValue("@autor", libro.Autor);
            command.Parameters.AddWithValue("@anio", libro.Anio);
            command.Parameters.AddWithValue("@categoria", libro.Categoria);
            command.Parameters.AddWithValue("@disponible", libro.Disponible ? 1 : 0);
            command.ExecuteNonQuery();
        }

        public bool Delete(string id)
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Libros WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public List<Libro> GetDisponibles()
        {
            var libros = new List<Libro>();
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Titulo, Autor, Anio, Categoria, Disponible FROM Libros WHERE Disponible = 1";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                libros.Add(MapFromReader(reader));
            }
            return libros;
        }

        public List<Libro> GetPrestados()
        {
            var libros = new List<Libro>();
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Titulo, Autor, Anio, Categoria, Disponible FROM Libros WHERE Disponible = 0";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                libros.Add(MapFromReader(reader));
            }
            return libros;
        }

        public int Count()
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Libros";
            var result = command.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : 0;
        }

        private static Libro MapFromReader(SqliteDataReader reader)
        {
            return new Libro
            {
                Id = reader.GetString(0),
                Titulo = reader.GetString(1),
                Autor = reader.GetString(2),
                Anio = reader.GetInt32(3),
                Categoria = reader.GetString(4),
                Disponible = reader.GetInt32(5) == 1
            };
        }
    }
}
