using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPi.Entidades
{
    public class Comentario
    {
        public Guid Id { get; set; }
        [Required]
        public required string Cuerpo { get; set; }
        public DateTime FeachaPublicacion { get; set; }
        public int LibroId { get; set; }
        // propiedad de navegacion
        public Libro? Libro{ get; set; }
    }
}
