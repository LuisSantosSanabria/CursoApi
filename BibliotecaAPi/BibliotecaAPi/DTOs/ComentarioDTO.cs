using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPi.DTOs
{
    public class ComentarioDTO
    {
        public Guid Id { get; set; }
        public required string Cuerpo { get; set; }
        public DateTime FeachaPublicacion { get; set; }
    }
}
