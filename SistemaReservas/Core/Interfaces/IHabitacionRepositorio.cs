using SistemaReservas.Core.Entidades;

namespace SistemaReservas.Core.Interfaces
{
    public interface IHabitacionRepositorio
    {
        Task<IEnumerable<Habitacion>> ListarTodasAsync();
        Task<Habitacion?> ObtenerPorIdAsync(int id);
        Task<int> CrearAsync(Habitacion habitacion);
        Task ActualizarAsync(Habitacion habitacion);
        Task<string> EliminarAsync(int id); // String para mensaje de error
    }
}
