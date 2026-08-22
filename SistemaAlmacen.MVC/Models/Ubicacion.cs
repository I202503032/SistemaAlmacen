namespace SistemaAlmacen.MVC.Models
{
    public class Ubicacion
    {
        public int IdUbicacion { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public bool Estado { get; set; }
    }
}
