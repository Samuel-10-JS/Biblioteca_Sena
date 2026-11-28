using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Biblioteca.Models;

namespace Biblioteca.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        public void Add(Usuario usuario)
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Usuarios (Documento, Nombre, Email, Telefono, Activo)
                VALUES (@documento, @nombre, @email, @telefono, @activo)";
            command.Parameters.AddWithValue("@documento", usuario.Documento);
            command.Parameters.AddWithValue("@nombre", usuario.Nombre);
            command.Parameters.AddWithValue("@email", usuario.Email);
            command.Parameters.AddWithValue("@telefono", usuario.Telefono);
            command.Parameters.AddWithValue("@activo", usuario.Activo ? 1 : 0);
            command.ExecuteNonQuery();
        }

        public Usuario? GetByDocumento(string documento)
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Documento, Nombre, Email, Telefono, Activo FROM Usuarios WHERE Documento = @documento";
            command.Parameters.AddWithValue("@documento", documento);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapFromReader(reader);
            }
            return null;
        }

        public List<Usuario> GetAll()
        {
            var usuarios = new List<Usuario>();
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Documento, Nombre, Email, Telefono, Activo FROM Usuarios";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                usuarios.Add(MapFromReader(reader));
            }
            return usuarios;
        }

        public void Update(Usuario usuario)
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Usuarios
                SET Nombre = @nombre, Email = @email, Telefono = @telefono, Activo = @activo
                WHERE Documento = @documento";
            command.Parameters.AddWithValue("@documento", usuario.Documento);
            command.Parameters.AddWithValue("@nombre", usuario.Nombre);
            command.Parameters.AddWithValue("@email", usuario.Email);
            command.Parameters.AddWithValue("@telefono", usuario.Telefono);
            command.Parameters.AddWithValue("@activo", usuario.Activo ? 1 : 0);
            command.ExecuteNonQuery();
        }

        public bool Delete(string documento)
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Usuarios WHERE Documento = @documento";
            command.Parameters.AddWithValue("@documento", documento);
            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public List<Usuario> GetActivos()
        {
            var usuarios = new List<Usuario>();
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Documento, Nombre, Email, Telefono, Activo FROM Usuarios WHERE Activo = 1";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                usuarios.Add(MapFromReader(reader));
            }
            return usuarios;
        }

        public List<Usuario> GetInactivos()
        {
            var usuarios = new List<Usuario>();
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Documento, Nombre, Email, Telefono, Activo FROM Usuarios WHERE Activo = 0";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                usuarios.Add(MapFromReader(reader));
            }
            return usuarios;
        }

        public int Count()
        {
            using var connection = DbConnectionFactory.CreateConnection();
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Usuarios";
            var result = command.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : 0;
        }

        private static Usuario MapFromReader(SqliteDataReader reader)
        {
            return new Usuario
            {
                Documento = reader.GetString(0),
                Nombre = reader.GetString(1),
                Email = reader.GetString(2),
                Telefono = reader.GetString(3),
                Activo = reader.GetInt32(4) == 1
            };
        }
    }
}
