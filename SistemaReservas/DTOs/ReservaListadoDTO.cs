namespace SistemaReservas.DTOs
{
    public class ReservaListadoDTO
    {
        public int IdReserva { get; set; }
        public string? Cliente { get; set; }
        public DateTime? FechaReserva { get; set; }
        public DateTime? FechaCheckIn { get; set; }
        public DateTime? FechaCheckOut { get; set; }
        public string? Estado { get; set; }
        public decimal? MontoTotalCalculado { get; set; }
        public string? Habitaciones { get; set; }
    }
}
