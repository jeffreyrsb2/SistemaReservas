namespace SistemaReservas.Core.Entidades
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string? NombreProducto { get; set; }
        public decimal? Precio { get; set; }
        public int? Stock { get; set; }
    }
}
