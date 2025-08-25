// Archivo COMPLETO: Controllers/ProductoController.cs
using Microsoft.AspNetCore.Mvc;
using SistemaReservas.Core.Entidades;
using SistemaReservas.Core.Interfaces;
using SistemaReservas.DTOs;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaReservas.Controllers
{
    public class ProductoController : BaseController
    {
        private readonly IProductoRepositorio _productoRepositorio;

        public ProductoController(IProductoRepositorio productoRepositorio)
        {
            _productoRepositorio = productoRepositorio;
        }

        public async Task<IActionResult> Index(string terminoBusqueda)
        {
            ViewData["FiltroActual"] = terminoBusqueda;
            var productos = await _productoRepositorio.ListarTodosAsync();
            if (!string.IsNullOrEmpty(terminoBusqueda))
            {
                var busqueda = terminoBusqueda.ToLower();
                productos = productos.Where(p => p.NombreProducto.ToLower().Contains(busqueda));
            }
            return View(productos);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(ProductoDTO productoDTO)
        {
            if (!ModelState.IsValid)
            {
                return View(productoDTO);
            }
            var producto = new Producto
            {
                NombreProducto = productoDTO.NombreProducto,
                Precio = productoDTO.Precio,
                Stock = productoDTO.Stock
            };
            await _productoRepositorio.CrearAsync(producto);
            TempData["Mensaje"] = "Producto creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Editar(int id)
        {
            var producto = await _productoRepositorio.ObtenerPorIdAsync(id);
            if (producto == null) return NotFound();

            var dto = new ProductoDTO
            {
                IdProducto = producto.IdProducto,
                NombreProducto = producto.NombreProducto,
                Precio = producto.Precio,
                Stock = producto.Stock
            };
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, ProductoDTO productoDTO)
        {
            if (id != productoDTO.IdProducto) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(productoDTO);
            }
            var producto = new Producto
            {
                IdProducto = productoDTO.IdProducto,
                NombreProducto = productoDTO.NombreProducto,
                Precio = productoDTO.Precio,
                Stock = productoDTO.Stock
            };
            await _productoRepositorio.ActualizarAsync(producto);
            TempData["Mensaje"] = "Producto actualizado exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Eliminar(int id)
        {
            var producto = await _productoRepositorio.ObtenerPorIdAsync(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost, ActionName("Eliminar")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var mensaje = await _productoRepositorio.EliminarAsync(id);
            TempData["Mensaje"] = mensaje;
            return RedirectToAction(nameof(Index));
        }
    }
}
