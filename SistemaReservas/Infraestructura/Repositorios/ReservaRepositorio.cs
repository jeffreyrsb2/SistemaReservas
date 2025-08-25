using Microsoft.Data.SqlClient;
using SistemaReservas.Core.Entidades;
using SistemaReservas.Core.Interfaces;
using System.Data;
using SistemaReservas.DTOs;

namespace SistemaReservas.Infraestructura.Repositorios
{
    public class ReservaRepositorio : IReservaRepositorio
    {
        private readonly string? _cadenaConexion;
        private readonly IHabitacionRepositorio _habitacionRepositorio;
        private readonly IProductoRepositorio _productoRepositorio;

        public ReservaRepositorio(IConfiguration configuration, IHabitacionRepositorio habitacionRepositorio, IProductoRepositorio productoRepositorio)
        {
            _cadenaConexion = configuration.GetConnectionString("CadenaSQL");
            _habitacionRepositorio = habitacionRepositorio;
            _productoRepositorio = new ProductoRepositorio(configuration);
        }

        public async Task<int> CrearAsync(Reserva reserva, List<int> idHabitaciones, List<ProductoItemDTO> productos)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                // Inicia la transacción
                await using (var transaccion = (SqlTransaction)await conexion.BeginTransactionAsync())
                {
                    try
                    {
                        // 1. Crear la cabecera de la reserva
                        var cmdReserva = new SqlCommand("usp_Reserva_Crear", conexion, transaccion);
                        cmdReserva.CommandType = CommandType.StoredProcedure;
                        cmdReserva.Parameters.AddWithValue("@IdCliente", reserva.IdCliente);
                        cmdReserva.Parameters.AddWithValue("@FechaCheckIn", reserva.FechaCheckIn);
                        cmdReserva.Parameters.AddWithValue("@FechaCheckOut", reserva.FechaCheckOut);
                        cmdReserva.Parameters.AddWithValue("@IdEstadoReserva", reserva.IdEstadoReserva);
                        cmdReserva.Parameters.AddWithValue("@Descuento", reserva.Descuento);
                        cmdReserva.Parameters.AddWithValue("@MontoTotalCalculado", reserva.MontoTotalCalculado);

                        var idReservaCreada = Convert.ToInt32(await cmdReserva.ExecuteScalarAsync());

                        // 2. Asociar cada habitación a la reserva
                        foreach (var idHabitacion in idHabitaciones)
                        {
                            // Necesitamos obtener el precio de la habitación para grabarlo
                            var habitacion = await _habitacionRepositorio.ObtenerPorIdAsync(idHabitacion);
                            decimal precioNoche = habitacion?.PrecioBaseNoche ?? 0;

                            var cmdHabitacion = new SqlCommand("usp_Reserva_AgregarHabitacion", conexion, transaccion);
                            cmdHabitacion.CommandType = CommandType.StoredProcedure;
                            cmdHabitacion.Parameters.AddWithValue("@IdReserva", idReservaCreada);
                            cmdHabitacion.Parameters.AddWithValue("@IdHabitacion", idHabitacion);
                            cmdHabitacion.Parameters.AddWithValue("@PrecioNocheGrabado", precioNoche);
                            await cmdHabitacion.ExecuteNonQueryAsync();
                        }

                        // 3. Asociar cada producto
                        if (productos != null)
                        {
                            foreach (var prod in productos)
                            {
                                var productoInfo = await _productoRepositorio.ObtenerPorIdAsync(prod.IdProducto);
                                var cmdProducto = new SqlCommand("usp_Reserva_AgregarProducto", conexion, transaccion);
                                cmdProducto.CommandType = CommandType.StoredProcedure;
                                cmdProducto.Parameters.AddWithValue("@IdReserva", idReservaCreada);
                                cmdProducto.Parameters.AddWithValue("@IdProducto", prod.IdProducto);
                                cmdProducto.Parameters.AddWithValue("@Cantidad", prod.Cantidad);
                                cmdProducto.Parameters.AddWithValue("@PrecioUnitarioGrabado", productoInfo.Precio);
                                await cmdProducto.ExecuteNonQueryAsync();
                            }
                        }


                        await transaccion.CommitAsync();
                        return idReservaCreada;
                    }
                    catch (Exception)
                    {
                        // Si algo falla
                        await transaccion.RollbackAsync();
                        throw;
                    }
                }
            }
        }

        public async Task<IEnumerable<ReservaListadoDTO>> ListarAsync()
        {
            var lista = new List<ReservaListadoDTO>();
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Reserva_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new ReservaListadoDTO
                            {
                                IdReserva = Convert.ToInt32(reader["IdReserva"]),
                                Cliente = reader["Cliente"].ToString(),
                                FechaReserva = Convert.ToDateTime(reader["FechaReserva"]),
                                FechaCheckIn = Convert.ToDateTime(reader["FechaCheckIn"]),
                                FechaCheckOut = Convert.ToDateTime(reader["FechaCheckOut"]),
                                Estado = reader["Estado"].ToString(),
                                MontoTotalCalculado = Convert.ToDecimal(reader["MontoTotalCalculado"]),
                                Habitaciones = reader["Habitaciones"]?.ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task EliminarAsync(int idReserva)
        {
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Reserva_Eliminar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdReserva", idReserva);
                    await comando.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Reserva?> ObtenerPorIdAsync(int idReserva)
        {
            Reserva? reserva = null;
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("SELECT * FROM Reserva WHERE IdReserva = @IdReserva", conexion))
                {
                    comando.Parameters.AddWithValue("@IdReserva", idReserva);
                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            reserva = new Reserva
                            {
                                IdReserva = Convert.ToInt32(reader["IdReserva"]),
                                IdCliente = Convert.ToInt32(reader["IdCliente"]),
                                FechaReserva = Convert.ToDateTime(reader["FechaReserva"]),
                                FechaCheckIn = Convert.ToDateTime(reader["FechaCheckIn"]),
                                FechaCheckOut = Convert.ToDateTime(reader["FechaCheckOut"]),
                                IdEstadoReserva = Convert.ToInt32(reader["IdEstadoReserva"]),
                                Descuento = Convert.ToDecimal(reader["Descuento"]),
                                MontoTotalCalculado = Convert.ToDecimal(reader["MontoTotalCalculado"])
                            };
                        }
                    }
                }
            }
            return reserva;
        }

        public async Task<IEnumerable<ReservaHabitacion>> ObtenerHabitacionesPorReservaIdAsync(int idReserva)
        {
            var lista = new List<ReservaHabitacion>();
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Reserva_ObtenerDetallesPorId", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdReserva", idReserva);

                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        await reader.NextResultAsync();

                        while (await reader.ReadAsync())
                        {
                            lista.Add(new ReservaHabitacion
                            {
                                IdHabitacion = Convert.ToInt32(reader["IdHabitacion"]),
                                InfoHabitacion = reader["InfoHabitacion"].ToString(),
                                PrecioNocheGrabado = Convert.ToDecimal(reader["PrecioNocheGrabado"])
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<IEnumerable<ReservaProducto>> ObtenerProductosPorReservaIdAsync(int idReserva)
        {
            var lista = new List<ReservaProducto>();
            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                using (var comando = new SqlCommand("usp_Reserva_ObtenerDetallesPorId", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@IdReserva", idReserva);
                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        await reader.NextResultAsync(); // Salta a habitaciones
                        await reader.NextResultAsync(); // Salta a productos
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new ReservaProducto
                            {
                                IdProducto = Convert.ToInt32(reader["IdProducto"]),
                                PrecioUnitarioGrabado = Convert.ToDecimal(reader["PrecioUnitarioGrabado"]),
                                Cantidad = Convert.ToInt32(reader["Cantidad"]),
                                NombreProducto = reader["NombreProducto"].ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task ActualizarAsync(Reserva reserva, List<int> nuevasHabitaciones, List<ProductoItemDTO> nuevosProductos)
        {
            // --- PASO 1: Leer todos los datos necesarios ANTES de la transacción ---
            var habitacionesActuales = (await ObtenerHabitacionesPorReservaIdAsync(reserva.IdReserva))
                                        .Select(h => h.IdHabitacion ?? 0).ToList();
            var productosActuales = (await ObtenerProductosPorReservaIdAsync(reserva.IdReserva)).ToList();

            using (var conexion = new SqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                await using (var transaccion = (SqlTransaction)await conexion.BeginTransactionAsync())
                {
                    try
                    {
                        // --- PASO 2: Escribir todos los cambios DENTRO de la transacción ---

                        // 2.1. Actualizar la cabecera de la reserva
                        var cmdReserva = new SqlCommand("usp_Reserva_Actualizar", conexion, transaccion);
                        cmdReserva.CommandType = CommandType.StoredProcedure;
                        cmdReserva.Parameters.AddWithValue("@IdReserva", reserva.IdReserva);
                        cmdReserva.Parameters.AddWithValue("@IdCliente", reserva.IdCliente);
                        cmdReserva.Parameters.AddWithValue("@FechaCheckIn", reserva.FechaCheckIn);
                        cmdReserva.Parameters.AddWithValue("@FechaCheckOut", reserva.FechaCheckOut);
                        cmdReserva.Parameters.AddWithValue("@IdEstadoReserva", reserva.IdEstadoReserva);
                        cmdReserva.Parameters.AddWithValue("@Descuento", reserva.Descuento);
                        cmdReserva.Parameters.AddWithValue("@MontoTotalCalculado", reserva.MontoTotalCalculado);
                        await cmdReserva.ExecuteNonQueryAsync();

                        // 2.2. Sincronizar Habitaciones
                        var habitacionesAAgregar = nuevasHabitaciones.Except(habitacionesActuales).ToList();
                        var habitacionesAQuitar = habitacionesActuales.Except(nuevasHabitaciones).ToList();

                        foreach (var idHab in habitacionesAQuitar)
                        {
                            var cmdQuitarHab = new SqlCommand("usp_Reserva_QuitarHabitacion", conexion, transaccion);
                            cmdQuitarHab.CommandType = CommandType.StoredProcedure;
                            cmdQuitarHab.Parameters.AddWithValue("@IdReserva", reserva.IdReserva);
                            cmdQuitarHab.Parameters.AddWithValue("@IdHabitacion", idHab);
                            await cmdQuitarHab.ExecuteNonQueryAsync();
                        }

                        foreach (var idHab in habitacionesAAgregar)
                        {
                            var habitacionInfo = await _habitacionRepositorio.ObtenerPorIdAsync(idHab);
                            var cmdAgregarHab = new SqlCommand("usp_Reserva_AgregarHabitacion", conexion, transaccion);
                            cmdAgregarHab.CommandType = CommandType.StoredProcedure;
                            cmdAgregarHab.Parameters.AddWithValue("@IdReserva", reserva.IdReserva);
                            cmdAgregarHab.Parameters.AddWithValue("@IdHabitacion", idHab);
                            cmdAgregarHab.Parameters.AddWithValue("@PrecioNocheGrabado", habitacionInfo?.PrecioBaseNoche ?? 0);
                            await cmdAgregarHab.ExecuteNonQueryAsync();
                        }

                        // 2.3. Sincronizar Productos
                        foreach (var prodNuevo in nuevosProductos)
                        {
                            var cmdProd = new SqlCommand("usp_Reserva_ActualizarProductoDetalle", conexion, transaccion);
                            cmdProd.CommandType = CommandType.StoredProcedure;
                            cmdProd.Parameters.AddWithValue("@IdReserva", reserva.IdReserva);
                            cmdProd.Parameters.AddWithValue("@IdProducto", prodNuevo.IdProducto);
                            cmdProd.Parameters.AddWithValue("@NuevaCantidad", prodNuevo.Cantidad);
                            await cmdProd.ExecuteNonQueryAsync();
                        }

                        var productosAQuitar = productosActuales.Where(p => !nuevosProductos.Any(np => np.IdProducto == p.IdProducto)).ToList();
                        foreach (var prodQuitar in productosAQuitar)
                        {
                            var cmdProd = new SqlCommand("usp_Reserva_ActualizarProductoDetalle", conexion, transaccion);
                            cmdProd.CommandType = CommandType.StoredProcedure;
                            cmdProd.Parameters.AddWithValue("@IdReserva", reserva.IdReserva);
                            cmdProd.Parameters.AddWithValue("@IdProducto", prodQuitar.IdProducto ?? 0);
                            cmdProd.Parameters.AddWithValue("@NuevaCantidad", 0); // Cantidad 0 para eliminar
                            await cmdProd.ExecuteNonQueryAsync();
                        }

                        await transaccion.CommitAsync();
                    }
                    catch (Exception)
                    {
                        await transaccion.RollbackAsync();
                        throw;
                    }
                }
            }
        }
    }
}
