namespace SistemaAlmacen.MVC.Models
{
    public class DetalleMovimiento
    {
        public int IdDetalle { get; set; }

        public int IdMovimiento { get; set; }

        public int IdBien { get; set; }

        public int Cantidad { get; set; }
    }
}