using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SugarEveSystem.Models;
using SugarEveSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace SugarEveSystem.Pages.Cotizaciones
{
    public class IndexModel : PageModel
    {
        private readonly SugarEveContext _context;

        public List<Cotizacion> Cotizaciones { get; set; } = new();
        public List<Cotizacion> CotizacionesFiltradas { get; set; } = new();
        public List<Cotizacion> AlertasProximas { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string Busqueda { get; set; }

        [BindProperty(SupportsGet = true)]
        public string FiltroServicio { get; set; }

        [BindProperty(SupportsGet = true)]
        public string FiltroEstado { get; set; }

        [BindProperty(SupportsGet = true)]
        public string FiltroFecha { get; set; }

        public IndexModel(SugarEveContext context) => _context = context;

        public async Task OnGetAsync()
        {
            // Fetch directly from EF Core Context with Include since we need related entities
            var cotizacionesQuery = _context.Cotizaciones
                .Include(c => c.Servicio)
                .Include(c => c.Detalles)
                    .ThenInclude(d => d.Servicio)
                .AsQueryable();

            Cotizaciones = await cotizacionesQuery.ToListAsync();

            // Alertas: proximas en 7 dias y confirmadas
            AlertasProximas = Cotizaciones
                .Where(c => c.Estado == "Confirmado" && c.EsProximo)
                .OrderBy(c => c.DiasRestantes)
                .ToList();

            // Aplicar filtros
            CotizacionesFiltradas = Cotizaciones
                .Where(c => string.IsNullOrEmpty(Busqueda) ||
                            (!string.IsNullOrEmpty(c.NombreCliente) && c.NombreCliente.Contains(Busqueda, StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrEmpty(c.Evento) && c.Evento.Contains(Busqueda, StringComparison.OrdinalIgnoreCase)))
                .Where(c => string.IsNullOrEmpty(FiltroServicio) || (c.Servicio?.Nombre == FiltroServicio))
                .Where(c => string.IsNullOrEmpty(FiltroEstado) || c.Estado == FiltroEstado)
                .Where(c => string.IsNullOrEmpty(FiltroFecha) || (c.FechaEvento.HasValue && c.FechaEvento.Value.ToString("yyyy-MM-dd") == FiltroFecha))
                .OrderBy(c => c.FechaEvento)
                .ToList();
        }
    }
}
