using System;
using System.Collections.Generic;
using System.Linq;
using Biblioteca.Exceptions;
using Biblioteca.Models;
using Biblioteca.Repositories;

namespace Biblioteca.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository repositorio;

        public UsuarioService(IUsuarioRepository repositorio)
        {
            this.repositorio = repositorio;
        }

        public Usuario CrearUsuario(Usuario usuario)
        {
            Validar(usuario);
            if (repositorio.ObtenerPorDocumento(usuario.Documento) != null)
            {
                throw new DatoDuplicadoException($"Ya existe un usuario registrado con el documento '{usuario.Documento}'.");
            }

            repositorio.Crear(usuario);
            return usuario;
        }

        public bool ActualizarUsuario(Usuario usuario)
        {
            Validar(usuario);
            return repositorio.Actualizar(usuario);
        }

        public bool EliminarUsuario(string documento)
        {
            Usuario? usuario = repositorio.ObtenerPorDocumento(documento);
            if (usuario == null)
            {
                throw new ReglaNegocioException($"El usuario con documento '{documento}' no existe.");
            }

            return repositorio.Eliminar(usuario.Id);
        }

        public IReadOnlyList<Usuario> ObtenerTodos()
        {
            return repositorio.ObtenerTodos();
        }

        public Usuario? BuscarPorDocumento(string documento)
        {
            return repositorio.ObtenerPorDocumento(documento);
        }

        public List<Usuario> BuscarPorNombre(string criterio)
        {
            if (string.IsNullOrWhiteSpace(criterio))
            {
                return new List<Usuario>();
            }

            return repositorio.ObtenerTodos()
                .Where(u => u.Nombre.Contains(criterio, StringComparison.OrdinalIgnoreCase)
                    || u.Documento.Contains(criterio, StringComparison.OrdinalIgnoreCase)
                    || u.Email.Contains(criterio, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Usuario> ObtenerActivos()
        {
            return repositorio.ObtenerTodos().Where(u => u.Activo).ToList();
        }

        public List<Usuario> ObtenerInactivos()
        {
            return repositorio.ObtenerTodos().Where(u => !u.Activo).ToList();
        }

        public int ObtenerTotalUsuarios()
        {
            return repositorio.Contar();
        }

        public int ObtenerTotalActivos()
        {
            return repositorio.ContarActivos();
        }

        public int ObtenerTotalInactivos()
        {
            return ObtenerTotalUsuarios() - ObtenerTotalActivos();
        }

        private static void Validar(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new ReglaNegocioException("El usuario es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(usuario.Documento))
            {
                throw new ReglaNegocioException("El documento del usuario es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
            {
                throw new ReglaNegocioException("El nombre del usuario es obligatorio.");
            }
        }
    }
}
