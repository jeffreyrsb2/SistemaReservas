namespace SistemaReservas.Core.Entidades
{
    public class ReservaHabitacion
    {
        public int IdReservaHabitacion { get; set; }
        public int? IdReserva { get; set; }
        public int? IdHabitacion { get; set; }
        public decimal? PrecioNocheGrabado { get; set; }
        public string? InfoHabitacion { get; set; }
    }
}
