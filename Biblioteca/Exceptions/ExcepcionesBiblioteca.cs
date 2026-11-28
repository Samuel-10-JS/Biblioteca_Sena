using System;

namespace Biblioteca.Exceptions
{
    public class BibliotecaException : Exception
    {
        public BibliotecaException(string mensaje) : base(mensaje)
        {
        }
    }

    public class DatoDuplicadoException : BibliotecaException
    {
        public DatoDuplicadoException(string mensaje) : base(mensaje)
        {
        }
    }

    public class ReglaNegocioException : BibliotecaException
    {
        public ReglaNegocioException(string mensaje) : base(mensaje)
        {
        }
    }

    public class LibroNoDisponibleException : BibliotecaException
    {
        public LibroNoDisponibleException(string mensaje) : base(mensaje)
        {
        }
    }
}
