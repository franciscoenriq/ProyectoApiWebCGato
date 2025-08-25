namespace BibliotecaAPI.DTOs
{
    public class AutorConLibros : AutorDTO
    {
        public List<LibroDTO> Libros { get; set; } = new List<LibroDTO>();
    }
}
