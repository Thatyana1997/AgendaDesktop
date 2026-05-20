using AgendaDesktop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaDesktop.Services
{
    public interface IContactoService
    {
        Task<List<Contacto>> ObtenerContactosAsync();
        Task<Contacto> ObtenerContactoPorIdAsync(int id);
        Task CrearContactoAsync(Contacto contacto);
        Task ModificarContactoAsync(Contacto contacto);
        Task EliminarContactoAsync(int id);
    }
}
