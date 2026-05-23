using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebBibliotecaREV.Models
{
    public class AutorREV
    {
        [Key]
        public int AutorId { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Nacionalidad { get; set; }

        // Relación con libros
        public ICollection<LibroREV> Libros { get; set; }
    }
}
