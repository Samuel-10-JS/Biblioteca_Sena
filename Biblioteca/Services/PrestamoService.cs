using System;
using System.Collections.Generic;
using Biblioteca.Models;
using Biblioteca.Repositories;

namespace Biblioteca.Services
{
    public class PrestamoService
    {
        private readonly IPrestamoRepository prestamoRepository;
        private readonly ILibroRepository libroRepository;
        private readonly IUsuarioRepository usuarioRepository;

        public PrestamoService(
            IPrestamoRepository prestamoRepository,
            ILibroRepository libroRepository,
            IUsuarioRepository usuarioRepository)
        {
            this.prestamoRepository = prestamoRepository;
            this.libroRepository = libroRepository;
            this.usuarioRepository = usuarioRepository;
        }

        public bool RegistrarPrestamo(Prestamo prestamo, out string mensaje)
        {
            if (prestamo == null)
            {
                mensaje = "Préstamo inválido.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(prestamo.Id))
            {
                mensaje = "El ID del préstamo es obligatorio.";
                return false;
            }

            if (prestamoRepository.GetById(prestamo.Id) != null)
            {
                mensaje = $"Ya existe un préstamo registrado con el ID '{prestamo.Id}'.";
                return false;
            }

            Libro libro = libroRepository.ObtenerPorId(prestamo.LibroPrestado.Id);
            if (libro == null)
            {
                mensaje = $"El libro '{prestamo.LibroPrestado.Id}' no existe en la base de datos.";
                return false;
            }

            Usuario usuario = usuarioRepository.ObtenerPorDocumento(prestamo.UsuarioPrestamo.Documento);
            if (usuario == null)
            {
                mensaje = $"El usuario '{prestamo.UsuarioPrestamo.Documento}' no existe en la base de datos.";
                return false;
            }

            if (!libro.Disponible)
            {
                mensaje = $"El libro '{libro.Titulo}' no está disponible: ya tiene un préstamo activo.";
                return false;
            }

            if (!usuario.Activo)
            {
                mensaje = $"El usuario '{usuario.Nombre}' está inactivo y no puede recibir préstamos.";
                return false;
            }

            prestamo.LibroPrestado = libro;
            prestamo.UsuarioPrestamo = usuario;
            libro.Disponible = false;
            libroRepository.Actualizar(libro);
            prestamoRepository.Add(prestamo);
            mensaje = $"Préstamo '{prestamo.Id}' registrado en SQLite.";
            return true;
        }

        public bool RegistrarDevolucion(string id, out string mensaje)
        {
            Prestamo prestamo = prestamoRepository.GetById(id);
            if (prestamo == null)
            {
                mensaje = $"El préstamo '{id}' no existe.";
                return false;
            }

            if (prestamo.Estado == EstadoPrestamo.Devuelto)
            {
                mensaje = $"El préstamo '{id}' ya fue devuelto el {prestamo.FechaDevolucion:yyyy-MM-dd}.";
                return false;
            }

            prestamo.FechaDevolucion = DateTime.Now;
            prestamo.Estado = EstadoPrestamo.Devuelto;
            prestamoRepository.Update(prestamo);

            Libro libro = libroRepository.ObtenerPorId(prestamo.LibroPrestado.Id);
            if (libro != null)
            {
                libro.Disponible = true;
                libroRepository.Actualizar(libro);
            }

            mensaje = $"Devolución del préstamo '{id}' registrada en SQLite.";
            return true;
        }

        public bool EliminarPrestamo(string id)
        {
            Prestamo prestamo = prestamoRepository.GetById(id);
            if (prestamo == null)
            {
                return false;
            }

            if (prestamo.Estado == EstadoPrestamo.Activo)
            {
                Libro libro = libroRepository.ObtenerPorId(prestamo.LibroPrestado.Id);
                if (libro != null)
                {
                    libro.Disponible = true;
                    libroRepository.Actualizar(libro);
                }
            }

            return prestamoRepository.Delete(id);
        }

        public List<Prestamo> ObtenerTodos()
        {
            return prestamoRepository.GetAll();
        }

        public Prestamo BuscarPorId(string id)
        {
            return prestamoRepository.GetById(id);
        }

        public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
        {
            var resultados = new List<Prestamo>();
            foreach (Prestamo prestamo in prestamoRepository.GetAll())
            {
                if (prestamo.Estado == estado)
                {
                    resultados.Add(prestamo);
                }
            }
            return resultados;
        }

        public List<Prestamo> ObtenerActivos()
        {
            return prestamoRepository.GetActivos();
        }

        public List<Prestamo> ObtenerDevueltos()
        {
            return prestamoRepository.GetDevueltos();
        }

        public List<Prestamo> ObtenerVencidos()
        {
            return prestamoRepository.GetVencidos();
        }

        public List<Prestamo> OrdenarPorFecha()
        {
            var prestamos = prestamoRepository.GetAll();
            prestamos.Sort((a, b) => a.FechaPrestamo.CompareTo(b.FechaPrestamo));
            return prestamos;
        }

        public void UpdatePrestamo(Prestamo prestamo)
        {
            if (prestamo != null)
            {
                prestamoRepository.Update(prestamo);
            }
        }

        public int ObtenerTotalPrestamos()
        {
            return prestamoRepository.Count();
        }

        public int ObtenerTotalActivos()
        {
            return ObtenerActivos().Count;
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
            return prestamoRepository.ObtenerPromedioDiasPrestamo();
        }
    }
}
