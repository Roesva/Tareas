using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebBibliotecaREV.Models
{
    public class UsuarioREV
    {
        [Key]
        public int UsuarioId { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Email { get; set; }

        // Relación con préstamos
        public ICollection<PrestamoREV> Prestamos { get; set; }
    }
}
