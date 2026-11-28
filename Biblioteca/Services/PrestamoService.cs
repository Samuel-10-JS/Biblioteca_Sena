using System;
using System.Collections.Generic;
using System.Linq;
using Biblioteca.Exceptions;
using Biblioteca.Models;
using Biblioteca.Repositories;

namespace Biblioteca.Services
{
    public class PrestamoService
    {
        private readonly IPrestamoRepository repositorio;
        private readonly ILibroRepository libroRepositorio;
        private readonly IUsuarioRepository usuarioRepositorio;

        public PrestamoService(
            IPrestamoRepository repositorio,
            ILibroRepository libroRepositorio,
            IUsuarioRepository usuarioRepositorio)
        {
            this.repositorio = repositorio;
            this.libroRepositorio = libroRepositorio;
            this.usuarioRepositorio = usuarioRepositorio;
        }

        public Prestamo RegistrarPrestamo(long libroId, string documentoUsuario, int diasPrestamo)
        {
            if (diasPrestamo <= 0)
            {
                throw new ReglaNegocioException("Los días de préstamo deben ser mayores que cero.");
            }

            Libro libro = libroRepositorio.ObtenerPorId(libroId)
                ?? throw new ReglaNegocioException($"El libro con ID {libroId} no existe.");

            Usuario usuario = usuarioRepositorio.ObtenerPorDocumento(documentoUsuario)
                ?? throw new ReglaNegocioException($"El usuario con documento '{documentoUsuario}' no existe.");

            if (!libro.Disponible)
            {
                throw new LibroNoDisponibleException($"El libro '{libro.Titulo}' no está disponible: tiene un préstamo activo.");
            }

            if (!usuario.Activo)
            {
                throw new ReglaNegocioException($"El usuario '{usuario.Nombre}' está inactivo y no puede recibir préstamos.");
            }

            var prestamo = new Prestamo(libro, usuario, DateTime.Now, diasPrestamo);
            repositorio.Crear(prestamo);

            libro.Disponible = false;
            libroRepositorio.Actualizar(libro);

            return prestamo;
        }

        public Prestamo RegistrarDevolucion(long id)
        {
            Prestamo prestamo = repositorio.ObtenerPorId(id)
                ?? throw new ReglaNegocioException($"El préstamo con ID {id} no existe.");

            if (prestamo.Estado == EstadoPrestamo.Devuelto)
            {
                throw new ReglaNegocioException($"El préstamo {id} ya fue devuelto el {prestamo.FechaDevolucion:yyyy-MM-dd}.");
            }

            prestamo.FechaDevolucion = DateTime.Now;
            prestamo.Estado = EstadoPrestamo.Devuelto;
            repositorio.Actualizar(prestamo);

            Libro libro = libroRepositorio.ObtenerPorId(prestamo.LibroId)
                ?? throw new ReglaNegocioException($"El libro con ID {prestamo.LibroId} no existe.");
            libro.Disponible = true;
            libroRepositorio.Actualizar(libro);

            return prestamo;
        }

        public bool EliminarPrestamo(long id)
        {
            Prestamo prestamo = repositorio.ObtenerPorId(id)
                ?? throw new ReglaNegocioException($"El préstamo con ID {id} no existe.");

            if (prestamo.Estado == EstadoPrestamo.Activo)
            {
                Libro? libro = libroRepositorio.ObtenerPorId(prestamo.LibroId);
                if (libro != null && !libro.Disponible)
                {
                    libro.Disponible = true;
                    libroRepositorio.Actualizar(libro);
                }
            }

            return repositorio.Eliminar(id);
        }

        public IReadOnlyList<Prestamo> ObtenerTodos()
        {
            return repositorio.ObtenerTodos();
        }

        public Prestamo? BuscarPorId(long id)
        {
            return repositorio.ObtenerPorId(id);
        }

        public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
        {
            return repositorio.ObtenerTodos().Where(p => p.Estado == estado).ToList();
        }

        public List<Prestamo> ObtenerActivos()
        {
            return BuscarPorEstado(EstadoPrestamo.Activo);
        }

        public List<Prestamo> ObtenerDevueltos()
        {
            return BuscarPorEstado(EstadoPrestamo.Devuelto);
        }

        public List<Prestamo> ObtenerVencidos()
        {
            return repositorio.ObtenerTodos().Where(p => p.EstaVencido()).ToList();
        }

        public List<Prestamo> OrdenarPorFecha()
        {
            return repositorio.ObtenerTodos().OrderBy(p => p.FechaPrestamo).ToList();
        }

        public int ObtenerTotalPrestamos()
        {
            return repositorio.Contar();
        }

        public int ObtenerTotalActivos()
        {
            return repositorio.ContarActivos();
        }

        public int ObtenerTotalDevueltos()
        {
            return ObtenerDevueltos().Count;
        }

        public int ObtenerTotalVencidos()
        {
            return ObtenerVencidos().Count;
        }

        public double ObtenerPromedioDiasPrestamo()
        {
            var prestamos = repositorio.ObtenerTodos();
            if (prestamos.Count == 0)
            {
                return 0.0;
            }

            return prestamos.Average(p => p.DiasTranscurridos());
        }
    }
}
