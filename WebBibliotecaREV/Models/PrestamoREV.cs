using System;
using System.ComponentModel.DataAnnotations;

namespace WebBibliotecaREV.Models
{
    public class PrestamoREV
    {
        [Key]
        public int PrestamoId { get; set; }

        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        public int UsuarioId { get; set; }
        public UsuarioREV Usuario { get; set; }

        public int LibroId { get; set; }
        public LibroREV Libro { get; set; }
    }
}
