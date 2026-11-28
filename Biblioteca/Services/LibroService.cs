using System;
using System.Collections.Generic;
using System.Linq;
using Biblioteca.Models;
using Biblioteca.Repositories;

namespace Biblioteca.Services
{
    public class LibroService
    {
        private readonly ILibroRepository libroRepository;

        public LibroService(ILibroRepository libroRepository)
        {
            this.libroRepository = libroRepository;
        }

        public void AgregarLibro(Libro libro)
        {
            if (libro != null)
            {
                libroRepository.Add(libro);
            }
        }

        public bool EliminarLibro(string id)
        {
            Libro libro = BuscarPorIdOIsbn(id);
            if (libro != null && libro.Disponible)
            {
                return libroRepository.Delete(id);
            }
            return false;
        }

        public List<Libro> ObtenerTodos()
        {
            return libroRepository.GetAll();
        }

        public Libro BuscarPorIdOIsbn(string id)
        {
            return libroRepository.GetById(id);
        }

        public List<Libro> BuscarPorTituloOAutor(string criterio)
        {
            List<Libro> resultados = new List<Libro>();
            foreach (Libro l in libroRepository.GetAll())
            {
                if (l.Titulo.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
                    l.Autor.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
                    l.Categoria.Contains(criterio, StringComparison.OrdinalIgnoreCase))
                {
                    resultados.Add(l);
                }
            }
            return resultados;
        }

        public List<Libro> ObtenerDisponibles()
        {
            return libroRepository.GetDisponibles();
        }

        public List<Libro> ObtenerPrestados()
        {
            return libroRepository.GetPrestados();
        }

        public List<Libro> OrdenarPorTitulo()
        {
            var libros = libroRepository.GetAll();
            libros.Sort((a, b) => string.Compare(a.Titulo, b.Titulo, StringComparison.OrdinalIgnoreCase));
            return libros;
        }

        public List<Libro> OrdenarPorAnio()
        {
            var libros = libroRepository.GetAll();
            libros.Sort((a, b) => a.Anio.CompareTo(b.Anio));
            return libros;
        }

        public void UpdateLibro(Libro libro)
        {
            if (libro != null)
            {
                libroRepository.Update(libro);
            }
        }

        public int ObtenerTotalLibros()
        {
            return libroRepository.Count();
        }

        public int ObtenerTotalDisponibles()
        {
            return ObtenerDisponibles().Count;
        }

        public int ObtenerTotalPrestados()
        {
            return ObtenerPrestados().Count;
        }
    }
}
