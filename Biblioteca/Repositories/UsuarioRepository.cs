using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Biblioteca.Data;
using Biblioteca.Exceptions;
using Biblioteca.Models;

namespace Biblioteca.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private const string Columnas = "id, documento, nombre, email, telefono, activo";
        private readonly Database database;

        public UsuarioRepository(Database database)
        {
            this.database = database;
        }

        public long Crear(Usuario usuario)
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO usuarios (documento, nombre, email, telefono, activo)
                VALUES (@documento, @nombre, @email, @telefono, @activo)
                RETURNING id";
            command.Parameters.AddWithValue("@documento", usuario.Documento);
            command.Parameters.AddWithValue("@nombre", usuario.Nombre);
            command.Parameters.AddWithValue("@email", usuario.Email);
            command.Parameters.AddWithValue("@telefono", usuario.Telefono);
            command.Parameters.AddWithValue("@activo", usuario.Activo ? 1 : 0);

            try
            {
                object? resultado = command.ExecuteScalar();
                usuario.Id = resultado != null ? Convert.ToInt64(resultado) : 0;
                return usuario.Id;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new DatoDuplicadoException($"Ya existe un usuario registrado con el documento '{usuario.Documento}'.");
            }
        }

        public IReadOnlyList<Usuario> ObtenerTodos()
        {
            var usuarios = new List<Usuario>();
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {Columnas} FROM usuarios ORDER BY id";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                usuarios.Add(MapearUsuario(reader));
            }
            return usuarios;
        }

        public Usuario? ObtenerPorId(long id)
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {Columnas} FROM usuarios WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearUsuario(reader) : null;
        }

        public Usuario? ObtenerPorDocumento(string documento)
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {Columnas} FROM usuarios WHERE documento = @documento";
            command.Parameters.AddWithValue("@documento", documento);
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapearUsuario(reader) : null;
        }

        public bool Actualizar(Usuario usuario)
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE usuarios
                SET documento = @documento, nombre = @nombre, email = @email,
                    telefono = @telefono, activo = @activo
                WHERE id = @id";
            command.Parameters.AddWithValue("@id", usuario.Id);
            command.Parameters.AddWithValue("@documento", usuario.Documento);
            command.Parameters.AddWithValue("@nombre", usuario.Nombre);
            command.Parameters.AddWithValue("@email", usuario.Email);
            command.Parameters.AddWithValue("@telefono", usuario.Telefono);
            command.Parameters.AddWithValue("@activo", usuario.Activo ? 1 : 0);

            try
            {
                return command.ExecuteNonQuery() > 0;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new DatoDuplicadoException($"Ya existe otro usuario registrado con el documento '{usuario.Documento}'.");
            }
        }

        public bool Eliminar(long id)
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM usuarios WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }

        public int Contar()
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM usuarios";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public int ContarActivos()
        {
            using var connection = database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM usuarios WHERE activo = 1";
            return Convert.ToInt32(command.ExecuteScalar());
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
