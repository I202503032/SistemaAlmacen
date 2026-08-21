namespace SistemaAlmacen.API.Models
{
    public class Bien
    {
        public int IdBien { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public int IdCategoria { get; set; }
        public int IdUbicacion { get; set; }
        public int Stock { get; set; }
        public string Estado { get; set; } = "Disponible";
    }
}