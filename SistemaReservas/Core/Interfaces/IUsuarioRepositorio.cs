using SistemaReservas.Core.Entidades;

namespace SistemaReservas.Core.Interfaces
{
    public interface IUsuarioRepositorio
    {
        Usuario? ValidarUsuario(string email, string clave);
    }
}
