using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SistemaReservas.DTOs
{
    public class ReservaCrearDTO
    {
        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int? IdCliente { get; set; }

        [Required(ErrorMessage = "La fecha de Check-In es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Check-In")]
        public DateTime? FechaCheckIn { get; set; }

        [Required(ErrorMessage = "La fecha de Check-Out es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Check-Out")]
        public DateTime? FechaCheckOut { get; set; }
        [Display(Name = "Descuento (S/)")]
        [Range(0, double.MaxValue, ErrorMessage = "El descuento no puede ser negativo.")]
        public decimal Descuento { get; set; } = 0;
        [Required(ErrorMessage = "Debe seleccionar al menos una habitación.")]
        [Display(Name = "Habitaciones")]
        public List<int>? IdHabitaciones { get; set; }
        public List<ProductoItemDTO>? Productos { get; set; } = new List<ProductoItemDTO>();

        // --- Dropdowns ---
        public IEnumerable<SelectListItem>? ListaClientes { get; set; }
        public IEnumerable<SelectListItem>? ListaHabitaciones { get; set; }
    }
}
