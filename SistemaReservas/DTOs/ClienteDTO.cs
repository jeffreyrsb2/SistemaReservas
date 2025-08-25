using System.ComponentModel.DataAnnotations;

namespace SistemaReservas.DTOs
{
    public class ClienteDTO
    {
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
        [Display(Name = "Tipo de Documento")]
        public int? IdTipoDocumento { get; set; }

        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [Display(Name = "Número de Documento")]
        public string? NumeroDocumento { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [Display(Name = "Nombre Completo o Razón Social")]
        public string? NombreCompleto { get; set; }

        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        public string? Email { get; set; }

        public string? Telefono { get; set; }
    }
}
