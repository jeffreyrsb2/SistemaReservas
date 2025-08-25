namespace SistemaReservas.Core.Entidades
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public int? IdTipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }
        public string? NombreCompleto { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }

        // Esta propiedad no existe en la tabla, se llena con SP
        public string? TipoDocumento { get; set; }
    }
}
