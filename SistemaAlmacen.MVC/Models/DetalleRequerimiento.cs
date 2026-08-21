namespace SistemaAlmacen.MVC.Models
{
    public class DetalleRequerimiento
    {
        public int IdDetalleReq { get; set; }

        public int IdRequerimiento { get; set; }

        public int IdBien { get; set; }

        public int Cantidad { get; set; }
    }
}