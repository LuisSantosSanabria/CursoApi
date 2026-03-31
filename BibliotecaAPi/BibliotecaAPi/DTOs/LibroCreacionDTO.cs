using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPi.DTOs
{
    public class LibroCreacionDTO
    {
        [StringLength(250, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string Titulo { get; set; }
        //llave foraena identicador del registro de otra tabla
        public List<int> AutoresIds { get; set; } = [];
    }
}
