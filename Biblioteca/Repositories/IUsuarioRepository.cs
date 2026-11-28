using System.Collections.Generic;
using Biblioteca.Models;

namespace Biblioteca.Repositories
{
    public interface IUsuarioRepository
    {
        void Add(Usuario usuario);
        Usuario? GetByDocumento(string documento);
        List<Usuario> GetAll();
        void Update(Usuario usuario);
        bool Delete(string documento);
        List<Usuario> GetActivos();
        List<Usuario> GetInactivos();
        int Count();
    }
}
