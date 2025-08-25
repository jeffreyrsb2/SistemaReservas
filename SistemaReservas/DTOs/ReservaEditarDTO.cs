using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaReservas.Core.Entidades;
using System.ComponentModel.DataAnnotations;

namespace SistemaReservas.DTOs
{
    public class ReservaEditarDTO
    {
        public int IdReserva { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int? IdCliente { get; set; }
        public string? NombreCliente { get; set; }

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

        // Datos para el resumen inicial
        public List<ReservaHabitacion>? HabitacionesActuales { get; set; }
        public List<ReservaProducto>? ProductosActuales { get; set; }

        // Datos para el POST
        public List<int>? IdHabitaciones { get; set; } = new List<int>();
        public List<ProductoItemDTO>? Productos { get; set; } = new List<ProductoItemDTO>();
    }
}
