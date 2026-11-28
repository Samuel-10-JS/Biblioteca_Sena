using System;
using System.Collections.Generic;
using System.Linq;
using Biblioteca.Models;
using Biblioteca.Repositories;

namespace Biblioteca.Services
{
    public class PrestamoService
    {
        private readonly IPrestamoRepository prestamoRepository;

        public PrestamoService(IPrestamoRepository prestamoRepository)
        {
            this.prestamoRepository = prestamoRepository;
        }

        public void AgregarPrestamo(Prestamo prestamo)
        {
            if (prestamo != null)
            {
                prestamoRepository.Add(prestamo);
            }
        }

        public bool EliminarPrestamo(string id)
        {
            Prestamo p = BuscarPorId(id);
            if (p != null)
            {
                return prestamoRepository.Delete(id);
            }
            return false;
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
            List<Prestamo> resultados = new List<Prestamo>();
            foreach (Prestamo p in prestamoRepository.GetAll())
            {
                if (p.Estado == estado)
                {
                    resultados.Add(p);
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
