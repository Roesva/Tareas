namespace WebBibliotecaREV.DTOs
{
    public class PrestamoDtoREV
    {
        public int IdPrestamo { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        // Datos relacionados
        public string UsuarioNombre { get; set; }
        public string LibroTitulo { get; set; }
    }
}
