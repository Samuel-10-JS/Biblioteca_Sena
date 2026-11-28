using System;
using System.Collections.Generic;
using System.Linq;
using Biblioteca.Models;
using Biblioteca.Repositories;

namespace Biblioteca.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            this.usuarioRepository = usuarioRepository;
        }

        public void AgregarUsuario(Usuario usuario)
        {
            if (usuario != null)
            {
                usuarioRepository.Add(usuario);
            }
        }

        public bool EliminarUsuario(string documento)
        {
            Usuario u = BuscarPorDocumento(documento);
            if (u != null)
            {
                return usuarioRepository.Delete(documento);
            }
            return false;
        }

        public List<Usuario> ObtenerTodos()
        {
            return usuarioRepository.GetAll();
        }

        public Usuario BuscarPorDocumento(string documento)
        {
            return usuarioRepository.GetByDocumento(documento);
        }

        public List<Usuario> BuscarPorNombre(string criterio)
        {
            List<Usuario> resultados = new List<Usuario>();
            foreach (Usuario u in usuarioRepository.GetAll())
            {
                if (u.Nombre.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
                    u.Documento.Contains(criterio, StringComparison.OrdinalIgnoreCase))
                {
                    resultados.Add(u);
                }
            }
            return resultados;
        }

        public List<Usuario> ObtenerActivos()
        {
            return usuarioRepository.GetActivos();
        }

        public List<Usuario> ObtenerInactivos()
        {
            return usuarioRepository.GetInactivos();
        }

        public List<Usuario> OrdenarPorNombre()
        {
            var usuarios = usuarioRepository.GetAll();
            usuarios.Sort((a, b) => string.Compare(a.Nombre, b.Nombre, StringComparison.OrdinalIgnoreCase));
            return usuarios;
        }

        public void UpdateUsuario(Usuario usuario)
        {
            if (usuario != null)
            {
                usuarioRepository.Update(usuario);
            }
        }

        public int ObtenerTotalUsuarios()
        {
            return usuarioRepository.Count();
        }

        public int ObtenerTotalActivos()
        {
            return ObtenerActivos().Count;
        }

        public int ObtenerTotalInactivos()
        {
            return ObtenerInactivos().Count;
        }
    }
}
