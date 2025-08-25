using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SistemaReservas.Core.Interfaces
{
    public interface ICatalogoRepositorio
    {
        Task<IEnumerable<SelectListItem>> ObtenerTiposDocumentoAsync();
        Task<IEnumerable<SelectListItem>> ObtenerTiposHabitacionAsync();
        Task<IEnumerable<SelectListItem>> ObtenerEstadosHabitacionAsync();
        Task<IEnumerable<SelectListItem>> ObtenerClientesParaDropdownAsync();
        Task<IEnumerable<SelectListItem>> ObtenerHabitacionesDisponiblesAsync();
        Task<IEnumerable<SelectListItem>> ObtenerProductosActivosAsync();
    }
}
