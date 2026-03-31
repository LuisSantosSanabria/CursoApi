namespace BibliotecaAPi.DTOs
{
    public class AutorDTO
    {
        // sirve para repre una ope de lectura o escri sobre una tabla de autores
        public int Id { get; set; }
        public required string NombreCompleto { get; set; }
        //listadi de libros como en la entidad normal

    }
}
