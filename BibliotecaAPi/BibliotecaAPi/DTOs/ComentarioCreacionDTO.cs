using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPi.DTOs
{
    public class ComentarioCreacionDTO
    {
        [Required]
        public required string Cuerpo { get; set; }
    }
}
