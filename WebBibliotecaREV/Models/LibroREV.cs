using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebBibliotecaREV.Models
{
    public class LibroREV
    {
        [Key]
        public int LibroId { get; set; }

        [Required]
        public string Titulo { get; set; }

        public int AutorId { get; set; }
        public AutorREV Autor { get; set; }
        public bool Disponible { get; set; }


        public int CategoriaId { get; set; }
        public CategoriaREV Categoria { get; set; }

        // Relación con préstamos
        public ICollection<PrestamoREV> Prestamos { get; set; }
    }
}
