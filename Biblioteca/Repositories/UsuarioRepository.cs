using System;
using System.Collections.Generic;
using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.Data.Sqlite;

namespace Biblioteca.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly Database _database;

        public UsuarioRepository(Database database)
        {
            _database = database;
        }

        public long Crear(Usuario usuario)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO usuarios (documento, nombre, email, telefono, activo)
                VALUES (@documento, @nombre, @email, @telefono, @activo)
                RETURNING id";
            command.Parameters.AddWithValue("@documento", usuario.Documento);
            command.Parameters.AddWithValue("@nombre", usuario.Nombre);
            command.Parameters.AddWithValue("@email", usuario.Email);
            command.Parameters.AddWithValue("@telefono", usuario.Telefono);
            command.Parameters.AddWithValue("@activo", usuario.Activo ? 1 : 0);
            var result = command.ExecuteScalar();
            return Convert.ToInt64(result);
        }

        public IReadOnlyList<Usuario> ObtenerTodos()
        {
            var usuarios = new List<Usuario>();
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT id, documento, nombre, email, telefono, activo FROM usuarios";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                usuarios.Add(MapearUsuario(reader));
            }
            return usuarios;
        }

        public Usuario? ObtenerPorId(long id)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT id, documento, nombre, email, telefono, activo FROM usuarios WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapearUsuario(reader);
            }
            return null;
        }

        public Usuario? ObtenerPorDocumento(string documento)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT id, documento, nombre, email, telefono, activo FROM usuarios WHERE documento = @documento";
            command.Parameters.AddWithValue("@documento", documento);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapearUsuario(reader);
            }
            return null;
        }

        public bool Actualizar(Usuario usuario)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE usuarios
                SET documento = @documento, nombre = @nombre, email = @email, telefono = @telefono, activo = @activo
                WHERE id = @id";
            command.Parameters.AddWithValue("@id", usuario.Id);
            command.Parameters.AddWithValue("@documento", usuario.Documento);
            command.Parameters.AddWithValue("@nombre", usuario.Nombre);
            command.Parameters.AddWithValue("@email", usuario.Email);
            command.Parameters.AddWithValue("@telefono", usuario.Telefono);
            command.Parameters.AddWithValue("@activo", usuario.Activo ? 1 : 0);
            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public bool Eliminar(long id)
        {
            using var connection = _database.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM usuarios WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        private static Usuario MapearUsuario(SqliteDataReader reader)
        {
            return new Usuario
            {
                Id = reader.GetInt64(0),
                Documento = reader.GetString(1),
                Nombre = reader.GetString(2),
                Email = reader.GetString(3),
                Telefono = reader.GetString(4),
                Activo = reader.GetInt32(5) == 1
            };
        }
    }
}
