namespace SistemaReservas.Core.Entidades
{
    public class ReservaProducto
    {
        public int IdReservaProducto { get; set; }
        public int? IdReserva { get; set; }
        public int? IdProducto { get; set; }
        public int? Cantidad { get; set; }
        public decimal? PrecioUnitarioGrabado { get; set; }
        public string? NombreProducto { get; set; }
    }
}
