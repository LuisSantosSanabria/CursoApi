using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPi.Entidades
{
    [PrimaryKey(nameof(AutorId), nameof(LibroId))]
    public class AutorLibro
    {
        public int AutorId { get; set; }
        public int LibroId { get; set; }
        public int Orden { get; set; }
        //propiedades de navegacion
        // me permite navegar entre entidades relacionadas
        public Libro? Libro { get; set; }
        public Autor? Autor { get; set; }
    }
}
