using System;
using System.Collections.Generic;
using Biblioteca.Models;

namespace Biblioteca.Repositories
{
    public interface IPrestamoRepository
    {
        long Crear(Prestamo prestamo);
        IReadOnlyList<Prestamo> ObtenerTodos();
        Prestamo? ObtenerPorId(long id);
        IReadOnlyList<Prestamo> ObtenerActivos();
        IReadOnlyList<Prestamo> ObtenerDevueltos();
        IReadOnlyList<Prestamo> ObtenerVencidos();
        bool Actualizar(Prestamo prestamo);
        bool Eliminar(long id);
        int ContarActivos();
        double ObtenerPromedioDiasPrestamo();
    }
}
