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
        bool Actualizar(Prestamo prestamo);
        bool RegistrarDevolucion(long id, DateTime fechaDevolucion);
        bool Eliminar(long id);
        int Contar();
        int ContarActivos();
    }
}
