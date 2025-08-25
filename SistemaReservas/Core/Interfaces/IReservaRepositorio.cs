using SistemaReservas.Core.Entidades;
using SistemaReservas.DTOs;

namespace SistemaReservas.Core.Interfaces
{
    public interface IReservaRepositorio
    {
        Task<IEnumerable<ReservaListadoDTO>> ListarAsync();
        Task<int> CrearAsync(Reserva reserva, List<int> idHabitaciones, List<ProductoItemDTO> productos);
        Task EliminarAsync(int idReserva);
        Task<Reserva?> ObtenerPorIdAsync(int idReserva);
        Task ActualizarAsync(Reserva reserva, List<int> idHabitaciones, List<ProductoItemDTO> productos);
        Task<IEnumerable<ReservaHabitacion>> ObtenerHabitacionesPorReservaIdAsync(int idReserva);
        Task<IEnumerable<ReservaProducto>> ObtenerProductosPorReservaIdAsync(int idReserva);
    }
}
