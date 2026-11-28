namespace Biblioteca.Models
{
    public class Libro
    {
        public long Id { get; set; }
        public string Isbn { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Anio { get; set; }
        public string Categoria { get; set; }
        public bool Disponible { get; set; }

        public Libro()
        {
            Id = 0;
            Isbn = "";
            Titulo = "";
            Autor = "";
            Anio = 2026;
            Categoria = "";
            Disponible = true;
        }

        public Libro(string isbn, string titulo, string autor, int anio, string categoria)
        {
            Id = 0;
            Isbn = isbn;
            Titulo = titulo;
            Autor = autor;
            Anio = anio;
            Categoria = categoria;
            Disponible = true;
        }

        public string ResumenCorto()
        {
            return $"Libro: {Titulo} - Autor: {Autor} (Disponible: {Disponible})";
        }

        public string DetalleCompleto()
        {
            return $"ID: {Id} | ISBN: {Isbn} | Título: {Titulo} | Autor: {Autor} | Año: {Anio} | Categoría: {Categoria} | Disponible: {Disponible}";
        }

        public override string ToString()
        {
            return ResumenCorto();
        }
    }
}
