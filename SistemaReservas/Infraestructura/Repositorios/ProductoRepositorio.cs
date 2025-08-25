using Microsoft.Data.SqlClient;
using SistemaReservas.Core.Entidades;
using SistemaReservas.Core.Interfaces;
using System.Data;

namespace SistemaReservas.Infraestructura.Repositorios
{
    public class ProductoRepositorio : IProductoRepositorio
    {
        private readonly string? _cadenaConexion;

        public ProductoRepositorio(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("CadenaSQL");
        }

        public async Task<IEnumerable<Producto>> ListarTodosAsync()
        {
            var lista = new List<Producto>();
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Producto_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new Producto
                            {
                                IdProducto = Convert.ToInt32(reader["IdProducto"]),
                                NombreProducto = reader["NombreProducto"].ToString(),
                                Precio = Convert.ToDecimal(reader["Precio"]),
                                Stock = Convert.ToInt32(reader["Stock"])
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            Producto? producto = null;
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Producto_ObtenerPorId", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdProducto", id);

                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            producto = new Producto
                            {
                                IdProducto = Convert.ToInt32(reader["IdProducto"]),
                                NombreProducto = reader["NombreProducto"].ToString(),
                                Precio = Convert.ToDecimal(reader["Precio"]),
                                Stock = Convert.ToInt32(reader["Stock"])
                            };
                        }
                    }
                }
            }
            return producto;
        }

        public async Task<int> CrearAsync(Producto producto)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Producto_Crear", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@NombreProducto", producto.NombreProducto);
                    comando.Parameters.AddWithValue("@Precio", producto.Precio);
                    comando.Parameters.AddWithValue("@Stock", producto.Stock);
                    var id = await comando.ExecuteScalarAsync();
                    return Convert.ToInt32(id);
                }
            }
        }

        public async Task ActualizarAsync(Producto producto)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Producto_Actualizar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdProducto", producto.IdProducto);
                    comando.Parameters.AddWithValue("@NombreProducto", producto.NombreProducto);
                    comando.Parameters.AddWithValue("@Precio", producto.Precio);
                    comando.Parameters.AddWithValue("@Stock", producto.Stock);
                    await comando.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<string> EliminarAsync(int id)
        {
            string mensaje = "Producto eliminado exitosamente.";
            try
            {
                using (var conexion = new SqlConnection(_cadenaConexion))
                {
                    await conexion.OpenAsync();
                    using (var comando = new SqlCommand("usp_Producto_Eliminar", conexion))
                    {
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.AddWithValue("@IdProducto", id);
                        await comando.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                mensaje = "No se puede eliminar el producto porque está asociado a una reserva.";
            }
            catch (Exception)
            {
                mensaje = "Ocurrió un error inesperado.";
            }
            return mensaje;
        }
    }
}
