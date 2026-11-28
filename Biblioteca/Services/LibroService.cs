using System;
using System.Collections.Generic;
using System.Linq;
using Biblioteca.Exceptions;
using Biblioteca.Models;
using Biblioteca.Repositories;

namespace Biblioteca.Services
{
    public class LibroService
    {
        private readonly ILibroRepository repositorio;

        public LibroService(ILibroRepository repositorio)
        {
            this.repositorio = repositorio;
        }

        public Libro CrearLibro(Libro libro)
        {
            Validar(libro);
            if (repositorio.ObtenerPorIsbn(libro.Isbn) != null)
            {
                throw new DatoDuplicadoException($"Ya existe un libro registrado con el ISBN '{libro.Isbn}'.");
            }

            repositorio.Crear(libro);
            return libro;
        }

        public bool ActualizarLibro(Libro libro)
        {
            Validar(libro);
            return repositorio.Actualizar(libro);
        }

        public bool EliminarLibro(long id)
        {
            Libro? libro = repositorio.ObtenerPorId(id);
            if (libro == null)
            {
                throw new ReglaNegocioException($"El libro con ID {id} no existe.");
            }

            if (!libro.Disponible)
            {
                throw new ReglaNegocioException($"El libro '{libro.Titulo}' está prestado y no se puede eliminar.");
            }

            return repositorio.Eliminar(id);
        }

        public IReadOnlyList<Libro> ObtenerTodos()
        {
            return repositorio.ObtenerTodos();
        }

        public Libro? BuscarPorId(long id)
        {
            return repositorio.ObtenerPorId(id);
        }

        public Libro? BuscarPorIsbn(string isbn)
        {
            return repositorio.ObtenerPorIsbn(isbn);
        }

        public List<Libro> BuscarPorCriterio(string criterio)
        {
            if (string.IsNullOrWhiteSpace(criterio))
            {
                return new List<Libro>();
            }

            return repositorio.ObtenerTodos()
                .Where(l => l.Titulo.Contains(criterio, StringComparison.OrdinalIgnoreCase)
                    || l.Autor.Contains(criterio, StringComparison.OrdinalIgnoreCase)
                    || l.Categoria.Contains(criterio, StringComparison.OrdinalIgnoreCase)
                    || l.Isbn.Contains(criterio, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Libro> ObtenerDisponibles()
        {
            return repositorio.ObtenerTodos().Where(l => l.Disponible).ToList();
        }

        public List<Libro> ObtenerPrestados()
        {
            return repositorio.ObtenerTodos().Where(l => !l.Disponible).ToList();
        }

        public List<Libro> OrdenarPorTitulo()
        {
            return repositorio.ObtenerTodos()
                .OrderBy(l => l.Titulo, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public List<Libro> OrdenarPorAnio()
        {
            return repositorio.ObtenerTodos().OrderBy(l => l.Anio).ToList();
        }

        public int ObtenerTotalLibros()
        {
            return repositorio.Contar();
        }

        public int ObtenerTotalDisponibles()
        {
            return repositorio.ContarDisponibles();
        }

        public int ObtenerTotalPrestados()
        {
            return ObtenerTotalLibros() - ObtenerTotalDisponibles();
        }

        private static void Validar(Libro libro)
        {
            if (libro == null)
            {
                throw new ReglaNegocioException("El libro es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(libro.Isbn))
            {
                throw new ReglaNegocioException("El ISBN del libro es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(libro.Titulo))
            {
                throw new ReglaNegocioException("El título del libro es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(libro.Autor))
            {
                throw new ReglaNegocioException("El autor del libro es obligatorio.");
            }

            if (libro.Anio <= 0)
            {
                throw new ReglaNegocioException("El año de publicación debe ser mayor que cero.");
            }
        }
    }
}
