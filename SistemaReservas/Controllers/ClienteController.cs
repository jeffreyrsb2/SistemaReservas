using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaReservas.Core.Entidades;
using SistemaReservas.Core.Interfaces;
using SistemaReservas.DTOs;
using SistemaReservas.Infraestructura.Repositorios;
using System.Threading.Tasks;

namespace SistemaReservas.Controllers
{
    public class ClienteController : BaseController
    {
        private readonly IClienteRepositorio _clienteRepositorio;
        private readonly ICatalogoRepositorio _catalogoRepositorio;

        public ClienteController(IClienteRepositorio clienteRepositorio, ICatalogoRepositorio catalogoRepositorio)
        {
            _clienteRepositorio = clienteRepositorio;
            _catalogoRepositorio = catalogoRepositorio;
        }

        private async Task CargarTiposDocumento()
        {
            ViewBag.TiposDocumento = await _catalogoRepositorio.ObtenerTiposDocumentoAsync();
        }

        // GET: /Cliente o /Cliente/Index
        public async Task<IActionResult> Index(string terminoBusqueda)
        {
            // Guardamos el término de búsqueda para mostrarlo de nuevo en la caja de texto
            ViewData["FiltroActual"] = terminoBusqueda;

            var clientes = await _clienteRepositorio.ListarTodosAsync();

            if (!String.IsNullOrEmpty(terminoBusqueda))
            {
                // Convertimos el término a minúsculas para una búsqueda no sensible a mayúsculas
                var busqueda = terminoBusqueda.ToLower();
                clientes = clientes.Where(c => c.NombreCompleto.ToLower().Contains(busqueda)
                                            || c.NumeroDocumento.Contains(busqueda));
            }

            return View(clientes);
        }

        // GET: /Cliente/Crear
        public async Task<IActionResult> CrearAsync()
        {
            await CargarTiposDocumento();
            return View();
        }

        // POST: /Cliente/Crear
        [HttpPost]
        public async Task<IActionResult> Crear(ClienteDTO clienteDTO)
        {
            await CargarTiposDocumento();

            if (!ModelState.IsValid)
            {
                return View(clienteDTO);
            }

            var cliente = new Cliente
            {
                IdTipoDocumento = clienteDTO.IdTipoDocumento,
                NumeroDocumento = clienteDTO.NumeroDocumento,
                NombreCompleto = clienteDTO.NombreCompleto,
                Email = clienteDTO.Email,
                Telefono = clienteDTO.Telefono
            };

            await _clienteRepositorio.CrearAsync(cliente);
            ViewBag.Exito = "Cliente registrado exitosamente.";
            ModelState.Clear();
            return View(new ClienteDTO());
        }

        // GET: /Cliente/Editar/5
        public async Task<IActionResult> Editar(int id)
        {
            var cliente = await _clienteRepositorio.ObtenerPorIdAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }

            var clienteDTO = new ClienteDTO
            {
                IdCliente = cliente.IdCliente,
                IdTipoDocumento = cliente.IdTipoDocumento,
                NumeroDocumento = cliente.NumeroDocumento,
                NombreCompleto = cliente.NombreCompleto,
                Email = cliente.Email,
                Telefono = cliente.Telefono
            };

            await CargarTiposDocumento();
            return View(clienteDTO);
        }

        // POST: /Cliente/Editar/5
        [HttpPost]
        public async Task<IActionResult> Editar(int id, ClienteDTO clienteDTO)
        {
            if (id != clienteDTO.IdCliente)
            {
                return BadRequest();
            }

            await CargarTiposDocumento();

            if (!ModelState.IsValid)
            {                
                return View(clienteDTO);
            }

            var cliente = new Cliente
            {
                IdCliente = clienteDTO.IdCliente,
                IdTipoDocumento = clienteDTO.IdTipoDocumento,
                NumeroDocumento = clienteDTO.NumeroDocumento,
                NombreCompleto = clienteDTO.NombreCompleto,
                Email = clienteDTO.Email,
                Telefono = clienteDTO.Telefono
            };

            await _clienteRepositorio.ActualizarAsync(cliente);
            ViewBag.Exito = "Cliente actualizado exitosamente.";
            return View(clienteDTO);
        }

        // GET: /Cliente/Eliminar/5
        public async Task<IActionResult> Eliminar(int id)
        {
            var cliente = await _clienteRepositorio.ObtenerPorIdAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return View(cliente);
        }

        // POST: /Cliente/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            await _clienteRepositorio.EliminarAsync(id);
            TempData["Mensaje"] = "Cliente eliminado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
