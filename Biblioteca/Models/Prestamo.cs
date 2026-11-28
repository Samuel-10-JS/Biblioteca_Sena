using System;

namespace Biblioteca.Models
{
    public class Prestamo
    {
        public long Id { get; set; }
        public long LibroId { get; set; }
        public long UsuarioId { get; set; }
        public Libro LibroPrestado { get; set; }
        public Usuario UsuarioPrestamo { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaLimite { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public EstadoPrestamo Estado { get; set; }

        public Prestamo()
        {
            Id = 0;
            LibroId = 0;
            UsuarioId = 0;
            LibroPrestado = new Libro();
            UsuarioPrestamo = new Usuario();
            FechaPrestamo = DateTime.Now;
            FechaLimite = DateTime.Now.AddDays(7);
            FechaDevolucion = null;
            Estado = EstadoPrestamo.Activo;
        }

        public Prestamo(Libro libro, Usuario usuario, DateTime fechaPrestamo, int diasPrestamo)
        {
            Id = 0;
            LibroId = libro.Id;
            UsuarioId = usuario.Id;
            LibroPrestado = libro;
            UsuarioPrestamo = usuario;
            FechaPrestamo = fechaPrestamo;
            FechaLimite = fechaPrestamo.AddDays(diasPrestamo);
            FechaDevolucion = null;
            Estado = EstadoPrestamo.Activo;
        }

        public bool EstaVencido()
        {
            if (Estado == EstadoPrestamo.Activo)
            {
                return DateTime.Now > FechaLimite;
            }
            return false;
        }

        public int DiasTranscurridos()
        {
            DateTime fechaFin = FechaDevolucion ?? DateTime.Now;
            TimeSpan diferencia = fechaFin - FechaPrestamo;
            return diferencia.Days;
        }

        public string ResumenCorto()
        {
            return $"Préstamo #{Id} - Libro: {LibroPrestado.Titulo} - Usuario: {UsuarioPrestamo.Nombre} [Estado: {Estado}]";
        }

        public string DetalleCompleto()
        {
            string fechaDevStr = FechaDevolucion.HasValue ? FechaDevolucion.Value.ToString("yyyy-MM-dd") : "Pendiente";
            return $"ID Préstamo: {Id} | Libro: {LibroPrestado.Titulo} | Usuario: {UsuarioPrestamo.Nombre} | Fecha: {FechaPrestamo:yyyy-MM-dd} | Límite: {FechaLimite:yyyy-MM-dd} | Devolución: {fechaDevStr} | Estado: {Estado} | Vencido: {EstaVencido()} | Días: {DiasTranscurridos()}";
        }

        public override string ToString()
        {
            return ResumenCorto();
        }
    }
}
