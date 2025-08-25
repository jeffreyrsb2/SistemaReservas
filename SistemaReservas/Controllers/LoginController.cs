
using Microsoft.AspNetCore.Mvc;
using SistemaReservas.Core.Interfaces;
using SistemaReservas.DTOs;

namespace SistemaReservas.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public LoginController(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(LoginDTO loginDTO)
        {
            if (!ModelState.IsValid)
            {
                return View(loginDTO);
            }

            var usuario = _usuarioRepositorio.ValidarUsuario(loginDTO.Email, loginDTO.Clave);

            if (usuario == null)
            {
                ViewBag.Error = "Credenciales incorrectas. Por favor, intente de nuevo.";
                return View(loginDTO);
            }

            HttpContext.Session.SetString("IdUsuario", usuario.IdUsuario.ToString());
            HttpContext.Session.SetString("NombreUsuario", usuario.NombreUsuario ?? "Usuario");
            HttpContext.Session.SetString("EmailUsuario", usuario.Email ?? "sin-email");

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}
