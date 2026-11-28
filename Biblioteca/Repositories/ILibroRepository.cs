using System.Collections.Generic;
using Biblioteca.Models;

namespace Biblioteca.Repositories
{
    public interface ILibroRepository
    {
        void Add(Libro libro);
        Libro? GetById(string id);
        List<Libro> GetAll();
        void Update(Libro libro);
        bool Delete(string id);
        List<Libro> GetDisponibles();
        List<Libro> GetPrestados();
        int Count();
    }
}
