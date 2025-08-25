namespace SistemaReservas.Core.Entidades
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public int? IdCliente { get; set; }
        public DateTime? FechaReserva { get; set; }
        public DateTime? FechaCheckIn { get; set; }
        public DateTime? FechaCheckOut { get; set; }
        public int? IdEstadoReserva { get; set; }
        public decimal? Descuento { get; set; }
        public decimal? MontoTotalCalculado { get; set; }
    }
}
