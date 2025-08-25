namespace SistemaReservas.Core.Entidades
{
    public class Habitacion
    {
        public int IdHabitacion { get; set; }
        public string? Numero { get; set; }
        public int? IdTipoHabitacion { get; set; }
        public int? IdEstadoHabitacion { get; set; }
        public bool? RequiereLimpieza { get; set; }

        public string? TipoHabitacion { get; set; }
        public string? Estado { get; set; }
        public decimal? PrecioBaseNoche { get; set; }
    }
}
