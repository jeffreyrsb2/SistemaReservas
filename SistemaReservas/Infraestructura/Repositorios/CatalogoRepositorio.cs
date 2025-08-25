using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using SistemaReservas.Core.Interfaces;
using System.Data;

namespace SistemaReservas.Infraestructura.Repositorios
{
    public class CatalogoRepositorio : ICatalogoRepositorio
    {
        private readonly string? _cadenaConexion;

        public CatalogoRepositorio(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("CadenaSQL");
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerTiposDocumentoAsync()
        {
            var lista = new List<SelectListItem>();
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Catalogo_ListarTiposDocumento", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new SelectListItem
                            {
                                Value = reader["IdTipoDocumento"].ToString(),
                                Text = reader["Descripcion"].ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerTiposHabitacionAsync()
        {
            var lista = new List<SelectListItem>();
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                var comando = new SqlCommand("usp_Catalogo_ListarTiposHabitacion", conexion);
                comando.CommandType = CommandType.StoredProcedure;
                using (var reader = await comando.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new SelectListItem
                        {
                            Value = reader["IdTipoHabitacion"].ToString(),
                            Text = reader["Descripcion"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerEstadosHabitacionAsync()
        {
            var lista = new List<SelectListItem>();
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                var comando = new SqlCommand("usp_Catalogo_ListarEstadosHabitacion", conexion);
                comando.CommandType = CommandType.StoredProcedure;
                using (var reader = await comando.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new SelectListItem
                        {
                            Value = reader["IdEstadoHabitacion"].ToString(),
                            Text = reader["Descripcion"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerClientesParaDropdownAsync()
        {
            var lista = new List<SelectListItem>();
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Catalogo_ListarClientes", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new SelectListItem
                            {
                                Value = reader["IdCliente"].ToString(),
                                Text = reader["NombreCompleto"].ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerHabitacionesDisponiblesAsync()
        {
            var lista = new List<SelectListItem>();
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Catalogo_ListarHabitacionesDisponibles", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new SelectListItem
                            {
                                Value = reader["IdHabitacion"].ToString(),
                                Text = reader["InfoHabitacion"].ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }
        public async Task<IEnumerable<SelectListItem>> ObtenerProductosActivosAsync()
        {
            var lista = new List<SelectListItem>();
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Catalogo_ListarProductosActivos", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new SelectListItem
                            {
                                Value = reader["IdProducto"].ToString(),
                                Text = reader["InfoProducto"].ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }
    }
}
