using Microsoft.AspNetCore.Mvc;
using SistemaReservas.Core.Entidades;
using SistemaReservas.Core.Interfaces;
using SistemaReservas.DTOs;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaReservas.Controllers
{
    public class ReservaController : BaseController
    {
        private readonly IReservaRepositorio _reservaRepositorio;
        private readonly ICatalogoRepositorio _catalogoRepositorio;
        private readonly IClienteRepositorio _clienteRepositorio;
        private readonly IHabitacionRepositorio _habitacionRepositorio;
        private readonly IProductoRepositorio _productoRepositorio;

        public ReservaController(
            IReservaRepositorio reservaRepositorio,
            ICatalogoRepositorio catalogoRepositorio,
            IClienteRepositorio clienteRepositorio,
            IHabitacionRepositorio habitacionRepositorio,
            IProductoRepositorio productoRepositorio)
        {
            _reservaRepositorio = reservaRepositorio;
            _catalogoRepositorio = catalogoRepositorio;
            _clienteRepositorio = clienteRepositorio;
            _habitacionRepositorio = habitacionRepositorio;
            _productoRepositorio = productoRepositorio;
        }

        public async Task<IActionResult> Index(string terminoBusqueda)
        {
            ViewData["FiltroActual"] = terminoBusqueda;

            var reservas = await _reservaRepositorio.ListarAsync();

            if (!string.IsNullOrEmpty(terminoBusqueda))
            {
                var busqueda = terminoBusqueda.ToLower();
                reservas = reservas.Where(r =>
                    (r.Cliente != null && r.Cliente.ToLower().Contains(busqueda)) ||
                    (r.Habitaciones != null && r.Habitaciones.Contains(terminoBusqueda))
                );
            }

            return View(reservas);
        }

        public async Task<IActionResult> Crear()
        {
            ViewBag.ListaProductos = await _catalogoRepositorio.ObtenerProductosActivosAsync();
            var reservaDTO = new ReservaCrearDTO
            {
                ListaHabitaciones = await _catalogoRepositorio.ObtenerHabitacionesDisponiblesAsync()
            };
            return View(reservaDTO);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(ReservaCrearDTO reservaDTO)
        {
            if (reservaDTO.IdCliente == null || reservaDTO.FechaCheckIn == null || reservaDTO.FechaCheckOut == null || !reservaDTO.IdHabitaciones.Any())
            {
                ViewBag.Error = "Debe seleccionar un cliente, fechas y al menos una habitación.";
                await RecargarCatalogosParaVista(reservaDTO);
                return View(reservaDTO);
            }
            if (reservaDTO.FechaCheckOut <= reservaDTO.FechaCheckIn)
            {
                ViewBag.Error = "La fecha de Check-Out debe ser posterior a la de Check-In.";
                await RecargarCatalogosParaVista(reservaDTO);
                return View(reservaDTO);
            }

            int numeroNoches = (reservaDTO.FechaCheckOut.Value - reservaDTO.FechaCheckIn.Value).Days;
            decimal totalHabitaciones = 0;
            foreach (var idHab in reservaDTO.IdHabitaciones)
            {
                var habitacionInfo = await _habitacionRepositorio.ObtenerPorIdAsync(idHab);
                if (habitacionInfo != null && habitacionInfo.PrecioBaseNoche.HasValue)
                {
                    totalHabitaciones += habitacionInfo.PrecioBaseNoche.Value * numeroNoches;
                }
            }

            decimal totalProductos = 0;
            if (reservaDTO.Productos != null)
            {
                foreach (var prod in reservaDTO.Productos)
                {
                    var prodInfo = await _productoRepositorio.ObtenerPorIdAsync(prod.IdProducto);
                    if (prodInfo != null && prodInfo.Precio.HasValue)
                    {
                        totalProductos += prodInfo.Precio.Value * prod.Cantidad;
                    }
                }
            }

            decimal subtotal = totalHabitaciones + totalProductos;
            decimal montoTotalFinal = subtotal - reservaDTO.Descuento;

            var reserva = new Reserva
            {
                IdCliente = reservaDTO.IdCliente,
                FechaCheckIn = reservaDTO.FechaCheckIn,
                FechaCheckOut = reservaDTO.FechaCheckOut,
                IdEstadoReserva = 1,
                Descuento = reservaDTO.Descuento,
                MontoTotalCalculado = montoTotalFinal
            };

            await _reservaRepositorio.CrearAsync(reserva, reservaDTO.IdHabitaciones, reservaDTO.Productos);

            TempData["Mensaje"] = $"Reserva creada exitosamente por un total de S/ {montoTotalFinal:N2}.";
            return RedirectToAction("Index");
        }

        private async Task RecargarCatalogosParaVista(ReservaCrearDTO reservaDTO)
        {
            ViewBag.ListaProductos = await _catalogoRepositorio.ObtenerProductosActivosAsync();
            reservaDTO.ListaHabitaciones = await _catalogoRepositorio.ObtenerHabitacionesDisponiblesAsync();
        }

        // --- MÉTODOS DE EDICIÓN ---

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var reserva = await _reservaRepositorio.ObtenerPorIdAsync(id);
            if (reserva == null) return NotFound();

            var cliente = await _clienteRepositorio.ObtenerPorIdAsync(reserva.IdCliente ?? 0);

            var dto = new ReservaEditarDTO
            {
                IdReserva = reserva.IdReserva,
                IdCliente = reserva.IdCliente,
                NombreCliente = cliente?.NombreCompleto,
                FechaCheckIn = reserva.FechaCheckIn,
                FechaCheckOut = reserva.FechaCheckOut,
                Descuento = reserva.Descuento ?? 0,
                HabitacionesActuales = (await _reservaRepositorio.ObtenerHabitacionesPorReservaIdAsync(id)).ToList(),
                ProductosActuales = (await _reservaRepositorio.ObtenerProductosPorReservaIdAsync(id)).ToList()
            };

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, ReservaEditarDTO reservaDTO)
        {
            if (id != reservaDTO.IdReserva)
            {
                return BadRequest();
            }

            // --- Validaciones de Negocio ---
            if (reservaDTO.IdCliente == null || reservaDTO.FechaCheckIn == null || reservaDTO.FechaCheckOut == null || (reservaDTO.IdHabitaciones == null || !reservaDTO.IdHabitaciones.Any()))
            {
                TempData["Error"] = "El cliente, las fechas y al menos una habitación son obligatorios.";
                return RedirectToAction(nameof(Editar), new { id = id });
            }
            if (reservaDTO.FechaCheckOut <= reservaDTO.FechaCheckIn)
            {
                TempData["Error"] = "La fecha de Check-Out debe ser posterior a la de Check-In.";
                return RedirectToAction(nameof(Editar), new { id = id });
            }

            // --- Recálculo Seguro del Total en el Backend ---
            int numeroNoches = (reservaDTO.FechaCheckOut.Value - reservaDTO.FechaCheckIn.Value).Days;
            decimal totalHabitaciones = 0;
            foreach (var idHab in reservaDTO.IdHabitaciones)
            {
                var habitacionInfo = await _habitacionRepositorio.ObtenerPorIdAsync(idHab);
                if (habitacionInfo != null && habitacionInfo.PrecioBaseNoche.HasValue)
                {
                    totalHabitaciones += habitacionInfo.PrecioBaseNoche.Value * numeroNoches;
                }
            }

            decimal totalProductos = 0;
            if (reservaDTO.Productos != null)
            {
                foreach (var prod in reservaDTO.Productos)
                {
                    var prodInfo = await _productoRepositorio.ObtenerPorIdAsync(prod.IdProducto);
                    if (prodInfo != null && prodInfo.Precio.HasValue)
                    {
                        totalProductos += prodInfo.Precio.Value * prod.Cantidad;
                    }
                }
            }

            decimal subtotal = totalHabitaciones + totalProductos;
            decimal montoTotalFinal = subtotal - reservaDTO.Descuento;

            // --- Mapeo y Actualización ---
            var reserva = new Reserva
            {
                IdReserva = reservaDTO.IdReserva,
                IdCliente = reservaDTO.IdCliente,
                FechaCheckIn = reservaDTO.FechaCheckIn,
                FechaCheckOut = reservaDTO.FechaCheckOut,
                IdEstadoReserva = 1, // Nota: En un sistema real, el estado podría tener su propia lógica de cambio.
                Descuento = reservaDTO.Descuento,
                MontoTotalCalculado = montoTotalFinal
            };

            await _reservaRepositorio.ActualizarAsync(reserva, reservaDTO.IdHabitaciones, reservaDTO.Productos);

            TempData["Mensaje"] = $"Reserva #{id} actualizada exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        // --- ENDPOINTS PARA AJAX ---
        [HttpGet]
        public async Task<IActionResult> BuscarClientes(string terminoBusqueda)
        {
            var clientes = await _clienteRepositorio.ListarTodosAsync();
            if (!string.IsNullOrEmpty(terminoBusqueda))
            {
                var busqueda = terminoBusqueda.ToLower();
                clientes = clientes.Where(c => c.NombreCompleto.ToLower().Contains(busqueda)
                                            || c.NumeroDocumento.Contains(busqueda));
            }
            var resultado = clientes.Select(c => new { c.IdCliente, c.NombreCompleto, c.NumeroDocumento });
            return Json(resultado);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarHabitaciones(string terminoBusqueda)
        {

            var habitaciones = await _habitacionRepositorio.ListarTodasAsync();

            var habitacionesDisponibles = habitaciones.Where(h => h.Estado == "Disponible");

            if (!string.IsNullOrEmpty(terminoBusqueda))
            {
                var busqueda = terminoBusqueda.ToLower();
                habitacionesDisponibles = habitacionesDisponibles.Where(h => h.Numero.ToLower().Contains(busqueda)
                                                                       || h.TipoHabitacion.ToLower().Contains(busqueda));
            }

            var resultado = habitacionesDisponibles.Select(h => new
            {
                value = h.IdHabitacion,
                text = $"{h.Numero} - {h.TipoHabitacion} (S/ {h.PrecioBaseNoche:N2})"
            });

            return Json(resultado);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarProductos(string terminoBusqueda)
        {
            var productos = await _catalogoRepositorio.ObtenerProductosActivosAsync();
            if (!string.IsNullOrEmpty(terminoBusqueda))
            {
                productos = productos.Where(p => p.Text.ToLower().Contains(terminoBusqueda.ToLower()));
            }
            return Json(productos);
        }

        [HttpPost, ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            await _reservaRepositorio.EliminarAsync(id);
            TempData["Mensaje"] = "Reserva eliminada exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> CargarFormularioCliente()
        {
            // Pasamos los tipos de documento necesarios para el dropdown del formulario
            ViewBag.TiposDocumento = await _catalogoRepositorio.ObtenerTiposDocumentoAsync();
            // Devolvemos la vista parcial del formulario, vacía.
            return PartialView("~/Views/Cliente/_ClienteFormulario.cshtml", new ClienteDTO());
        }

        [HttpPost]
        public async Task<IActionResult> CrearNuevoCliente([FromBody] ClienteDTO clienteDTO)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors)
                                               .Select(e => e.ErrorMessage)
                                               .ToList();
                return Json(new { exito = false, errores = errores });
            }

            var cliente = new Cliente
            {
                IdTipoDocumento = clienteDTO.IdTipoDocumento,
                NumeroDocumento = clienteDTO.NumeroDocumento,
                NombreCompleto = clienteDTO.NombreCompleto,
                Email = clienteDTO.Email,
                Telefono = clienteDTO.Telefono
            };

            int nuevoId = await _clienteRepositorio.CrearAsync(cliente);

            return Json(new { exito = true, idCliente = nuevoId, nombre = cliente.NombreCompleto });
        }
    }
}
