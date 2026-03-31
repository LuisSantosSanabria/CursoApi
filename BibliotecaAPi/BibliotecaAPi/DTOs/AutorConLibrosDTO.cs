namespace BibliotecaAPi.DTOs
{
    public class AutorConLibrosDTO: AutorDTO
    {
        public List<LibroDTO> Libros { get; set; } = [];
        //public List<LibroDTO> Libros { get; set; } = new List<LibroDTO>();
        // es lo mismo pero mas actualizado
    }
}
