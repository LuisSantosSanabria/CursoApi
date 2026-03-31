using BibliotecaAPi.Entidades;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPi.Datos
{
    // es la pieza central donde conf cuales van a ser la tablas de mi Db y tabien conexion string 
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // configurar la tabla de autores
        }

            // quiero que se cree una tabla en mi Bd a partir de 
        public DbSet<Autor> Autores { get; set; }
        // configurar la tabla de libros
        public DbSet<Libro> Libros { get; set; }

        public DbSet<Comentario> Comentarios { get; set; }
        // es lo mismo que decir select * from comentarios
        //CRear tabla intermedia para muvhos a muchos
        public DbSet<AutorLibro> AutoresLibros { get; set; }
    }
}
