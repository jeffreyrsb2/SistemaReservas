using SistemaReservas.Core.Entidades;

namespace SistemaReservas.Core.Interfaces
{
    public interface IProductoRepositorio
    {
        Task<IEnumerable<Producto>> ListarTodosAsync();
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task<int> CrearAsync(Producto producto);
        Task ActualizarAsync(Producto producto);
        Task<string> EliminarAsync(int id);
    }
}
