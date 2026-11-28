using System;
using System.Collections.Generic;
using Biblioteca.Models;

namespace Biblioteca.Repositories
{
    public interface IPrestamoRepository
    {
        void Add(Prestamo prestamo);
        Prestamo? GetById(string id);
        List<Prestamo> GetAll();
        void Update(Prestamo prestamo);
        bool Delete(string id);
        List<Prestamo> GetActivos();
        List<Prestamo> GetDevueltos();
        List<Prestamo> GetVencidos();
        int Count();
        double ObtenerPromedioDiasPrestamo();
    }
}
