using Microsoft.Data.SqlClient;
using SistemaReservas.Core.Entidades;
using SistemaReservas.Core.Interfaces;
using System.Data;

namespace SistemaReservas.Infraestructura.Repositorios
{
    public class ClienteRepositorio : IClienteRepositorio
    {
        private readonly string? _cadenaConexion;

        public ClienteRepositorio(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("CadenaSQL");
        }

        public async Task<IEnumerable<Cliente>> ListarTodosAsync()
        {
            var listaClientes = new List<Cliente>();
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Cliente_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            listaClientes.Add(new Cliente
                            {
                                IdCliente = Convert.ToInt32(reader["IdCliente"]),
                                NumeroDocumento = reader["NumeroDocumento"].ToString(),
                                NombreCompleto = reader["NombreCompleto"].ToString(),
                                Email = reader["Email"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                TipoDocumento = reader["TipoDocumento"].ToString()
                            });
                        }
                    }
                }
            }
            return listaClientes;
        }

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            Cliente? cliente = null;
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Cliente_ObtenerPorId", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdCliente", id);

                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            cliente = new Cliente
                            {
                                IdCliente = Convert.ToInt32(reader["IdCliente"]),
                                IdTipoDocumento = Convert.ToInt32(reader["IdTipoDocumento"]),
                                NumeroDocumento = reader["NumeroDocumento"].ToString(),
                                NombreCompleto = reader["NombreCompleto"].ToString(),
                                Email = reader["Email"].ToString(),
                                Telefono = reader["Telefono"].ToString()
                            };
                        }
                    }
                }
            }
            return cliente;
        }

        public async Task<int> CrearAsync(Cliente cliente)
        {
            int idClienteCreado = 0;
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Cliente_Crear", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdTipoDocumento", cliente.IdTipoDocumento);
                    comando.Parameters.AddWithValue("@NumeroDocumento", cliente.NumeroDocumento);
                    comando.Parameters.AddWithValue("@NombreCompleto", cliente.NombreCompleto);
                    comando.Parameters.AddWithValue("@Email", cliente.Email);
                    comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);

                    var resultado = await comando.ExecuteScalarAsync();
                    if (resultado != null)
                    {
                        idClienteCreado = Convert.ToInt32(resultado);
                    }
                }
            }
            return idClienteCreado;
        }

        public async Task ActualizarAsync(Cliente cliente)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Cliente_Actualizar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
                    comando.Parameters.AddWithValue("@IdTipoDocumento", cliente.IdTipoDocumento);
                    comando.Parameters.AddWithValue("@NumeroDocumento", cliente.NumeroDocumento);
                    comando.Parameters.AddWithValue("@NombreCompleto", cliente.NombreCompleto);
                    comando.Parameters.AddWithValue("@Email", cliente.Email);
                    comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);

                    await comando.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task EliminarAsync(int id)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Cliente_Eliminar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdCliente", id);
                    await comando.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
