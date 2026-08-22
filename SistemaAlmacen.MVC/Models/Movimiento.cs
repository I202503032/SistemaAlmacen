namespace SistemaAlmacen.MVC.Models
{
    public class Movimiento
    {
        public int IdMovimiento { get; set; }

        public string TipoMovimiento { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        public int IdUsuario { get; set; }

        public string? Observacion { get; set; }
    }
}
