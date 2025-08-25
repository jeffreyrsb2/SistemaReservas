using SistemaReservas.Core.Entidades;

namespace SistemaReservas.Core.Interfaces
{
    public interface IClienteRepositorio
    {
        Task<IEnumerable<Cliente>> ListarTodosAsync();
        Task<Cliente?> ObtenerPorIdAsync(int id);
        Task<int> CrearAsync(Cliente cliente);
        Task ActualizarAsync(Cliente cliente);
        Task EliminarAsync(int id);
    }
}
