using Microsoft.AspNetCore.Mvc;
using SistemaReservas.Core.Entidades;
using SistemaReservas.Core.Interfaces;
using SistemaReservas.DTOs;

namespace SistemaReservas.Controllers
{
    public class HabitacionController : BaseController
    {
        private readonly IHabitacionRepositorio _habitacionRepositorio;
        private readonly ICatalogoRepositorio _catalogoRepositorio;

        public HabitacionController(IHabitacionRepositorio habitacionRepositorio, ICatalogoRepositorio catalogoRepositorio)
        {
            _habitacionRepositorio = habitacionRepositorio;
            _catalogoRepositorio = catalogoRepositorio;
        }

        private async Task CargarCatalogos()
        {
            ViewBag.TiposHabitacion = await _catalogoRepositorio.ObtenerTiposHabitacionAsync();
            ViewBag.EstadosHabitacion = await _catalogoRepositorio.ObtenerEstadosHabitacionAsync();
        }

        public async Task<IActionResult> Index(string terminoBusqueda)
        {
            ViewData["FiltroActual"] = terminoBusqueda;
            var habitaciones = await _habitacionRepositorio.ListarTodasAsync();
            if (!String.IsNullOrEmpty(terminoBusqueda))
            {
                var busqueda = terminoBusqueda.ToLower();
                habitaciones = habitaciones.Where(h => h.Numero.ToLower().Contains(busqueda)
                                                  || h.TipoHabitacion.ToLower().Contains(busqueda));
            }
            return View(habitaciones);
        }

        public async Task<IActionResult> Crear()
        {
            await CargarCatalogos();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(HabitacionDTO habitacionDTO)
        {
            await CargarCatalogos();
            if (!ModelState.IsValid)
            {
                return View(habitacionDTO);
            }
            var habitacion = new Habitacion
            {
                Numero = habitacionDTO.Numero,
                IdTipoHabitacion = habitacionDTO.IdTipoHabitacion,
                IdEstadoHabitacion = habitacionDTO.IdEstadoHabitacion,
                RequiereLimpieza = habitacionDTO.RequiereLimpieza
            };
            await _habitacionRepositorio.CrearAsync(habitacion);
            ViewBag.Exito = "Habitación registrada exitosamente.";
            ModelState.Clear();
            return View(new HabitacionDTO());
        }

        public async Task<IActionResult> Editar(int id)
        {
            var habitacion = await _habitacionRepositorio.ObtenerPorIdAsync(id);
            if (habitacion == null) return NotFound();

            var habitacionDTO = new HabitacionDTO
            {
                IdHabitacion = habitacion.IdHabitacion,
                Numero = habitacion.Numero,
                IdTipoHabitacion = habitacion.IdTipoHabitacion,
                IdEstadoHabitacion = habitacion.IdEstadoHabitacion,
                RequiereLimpieza = habitacion.RequiereLimpieza ?? false
            };

            await CargarCatalogos();
            return View(habitacionDTO);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, HabitacionDTO habitacionDTO)
        {
            if (id != habitacionDTO.IdHabitacion) return BadRequest();

            await CargarCatalogos();
            if (!ModelState.IsValid)
            {
                return View(habitacionDTO);
            }

            var habitacion = new Habitacion
            {
                IdHabitacion = habitacionDTO.IdHabitacion,
                Numero = habitacionDTO.Numero,
                IdTipoHabitacion = habitacionDTO.IdTipoHabitacion,
                IdEstadoHabitacion = habitacionDTO.IdEstadoHabitacion,
                RequiereLimpieza = habitacionDTO.RequiereLimpieza
            };
            await _habitacionRepositorio.ActualizarAsync(habitacion);
            ViewBag.Exito = "Habitación actualizada exitosamente.";
            return View(habitacionDTO);
        }

        public async Task<IActionResult> Eliminar(int id)
        {
            var habitacion = await _habitacionRepositorio.ObtenerPorIdAsync(id);
            if (habitacion == null) return NotFound();
            return View(habitacion);
        }

        [HttpPost, ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var mensaje = await _habitacionRepositorio.EliminarAsync(id);
            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }
    }
}
