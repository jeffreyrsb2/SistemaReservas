using Microsoft.Data.SqlClient;
using SistemaReservas.Core.Entidades;
using SistemaReservas.Core.Interfaces;
using System.Data;

namespace SistemaReservas.Infraestructura.Repositorios
{
    public class HabitacionRepositorio : IHabitacionRepositorio
    {
        private readonly string? _cadenaConexion;

        public HabitacionRepositorio(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("CadenaSQL");
        }

        public async Task<IEnumerable<Habitacion>> ListarTodasAsync()
        {
            var lista = new List<Habitacion>();
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Habitacion_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new Habitacion
                            {
                                IdHabitacion = Convert.ToInt32(reader["IdHabitacion"]),
                                Numero = reader["Numero"].ToString(),
                                TipoHabitacion = reader["TipoHabitacion"].ToString(),
                                Estado = reader["Estado"].ToString(),
                                RequiereLimpieza = Convert.ToBoolean(reader["RequiereLimpieza"]),
                                PrecioBaseNoche = Convert.ToDecimal(reader["PrecioBaseNoche"])
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<Habitacion?> ObtenerPorIdAsync(int id)
        {
            Habitacion? habitacion = null;
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Habitacion_ObtenerPorId", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdHabitacion", id);

                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            habitacion = new Habitacion
                            {
                                IdHabitacion = Convert.ToInt32(reader["IdHabitacion"]),
                                Numero = reader["Numero"].ToString(),
                                IdTipoHabitacion = Convert.ToInt32(reader["IdTipoHabitacion"]),
                                IdEstadoHabitacion = Convert.ToInt32(reader["IdEstadoHabitacion"]),
                                RequiereLimpieza = Convert.ToBoolean(reader["RequiereLimpieza"]),
                                PrecioBaseNoche = Convert.ToDecimal(reader["PrecioBaseNoche"]) // <--- AÑADIR ESTA LÍNEA
                            };
                        }
                    }
                }
            }
            return habitacion;
        }

        public async Task<int> CrearAsync(Habitacion habitacion)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Habitacion_Crear", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@Numero", habitacion.Numero);
                    comando.Parameters.AddWithValue("@IdTipoHabitacion", habitacion.IdTipoHabitacion);
                    comando.Parameters.AddWithValue("@IdEstadoHabitacion", habitacion.IdEstadoHabitacion);

                    // ExecuteScalarAsync devuelve la primera columna de la primera fila (en nuestro SP, el nuevo ID)
                    var id = await comando.ExecuteScalarAsync();
                    return Convert.ToInt32(id);
                }
            }
        }

        public async Task ActualizarAsync(Habitacion habitacion)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Habitacion_Actualizar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdHabitacion", habitacion.IdHabitacion);
                    comando.Parameters.AddWithValue("@Numero", habitacion.Numero);
                    comando.Parameters.AddWithValue("@IdTipoHabitacion", habitacion.IdTipoHabitacion);
                    comando.Parameters.AddWithValue("@IdEstadoHabitacion", habitacion.IdEstadoHabitacion);
                    comando.Parameters.AddWithValue("@RequiereLimpieza", habitacion.RequiereLimpieza);
                    await comando.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<string> EliminarAsync(int id)
        {
            string mensaje = "Habitación eliminada exitosamente.";
            try
            {
                using (var conexion = new SqlConnection(_cadenaConexion))
                {
                    await conexion.OpenAsync();
                    using (var comando = new SqlCommand("usp_Habitacion_Eliminar", conexion))
                    {
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.AddWithValue("@IdHabitacion", id);
                        await comando.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                mensaje = "No se puede eliminar la habitación porque está asignada a una reserva.";
            }
            catch (Exception)
            {
                mensaje = "Ocurrió un error inesperado al intentar eliminar.";
            }
            return mensaje;
        }
    }
}
