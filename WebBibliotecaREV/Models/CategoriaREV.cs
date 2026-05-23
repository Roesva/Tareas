using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebBibliotecaREV.Models
{
    public class CategoriaREV
    {
        [Key]
        public int CategoriaId { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        // Relación con libros
        public ICollection<LibroREV> Libros { get; set; }
    }
}
