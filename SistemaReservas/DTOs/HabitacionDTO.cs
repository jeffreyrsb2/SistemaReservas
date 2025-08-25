using System.ComponentModel.DataAnnotations;

namespace SistemaReservas.DTOs
{
    public class HabitacionDTO
    {
        public int IdHabitacion { get; set; }

        [Required(ErrorMessage = "El número es obligatorio.")]
        [Display(Name = "Número de Habitación")]
        public string? Numero { get; set; }

        [Required(ErrorMessage = "El tipo es obligatorio.")]
        [Display(Name = "Tipo de Habitación")]
        public int? IdTipoHabitacion { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [Display(Name = "Estado Actual")]
        public int? IdEstadoHabitacion { get; set; }

        [Display(Name = "¿Requiere Limpieza?")]
        public bool RequiereLimpieza { get; set; }
    }
}
