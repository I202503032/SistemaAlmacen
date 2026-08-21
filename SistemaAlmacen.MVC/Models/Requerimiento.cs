namespace SistemaAlmacen.MVC.Models
{
    public class Requerimiento
    {
        public int IdRequerimiento { get; set; }

        public DateTime Fecha { get; set; }

        public int IdUsuario { get; set; }

        public string Estado { get; set; } = "PENDIENTE";

        public string? Observacion { get; set; }
    }
}