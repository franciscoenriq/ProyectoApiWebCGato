using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPI.DTOs
{
    public class LibroCreacionDTO
    {
        [Required]
        [StringLength(250, ErrorMessage = "el campo {0} debe tener {1} caracteres o menos")]
        public required string Nombre { get; set; }
        public List<int> AutoresIds { get; set; } = [];
    }
}
