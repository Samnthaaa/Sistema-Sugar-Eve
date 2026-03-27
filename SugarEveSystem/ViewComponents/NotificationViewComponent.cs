using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SugarEveSystem.Data;
using SugarEveSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SugarEveSystem.ViewComponents
{
    public class NotificationViewComponent : ViewComponent
    {
        private readonly SugarEveContext _context;

        public NotificationViewComponent(SugarEveContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var hoy = DateTime.Today;
            var proximo = hoy.AddDays(7); // Ver eventos de la próxima semana

            // Obtener cotizaciones próximas
            var cotizaciones = await _context.Cotizaciones
                .Where(c => c.FechaEvento >= hoy && c.FechaEvento <= proximo)
                .OrderBy(c => c.FechaEvento)
                .ToListAsync();

            // Obtener IDs de notificaciones ya vistas
            var vistasIds = await _context.NotificacionesLeidas
                .Select(n => n.CotizacionId)
                .ToListAsync();

            var model = new NotificationViewModel
            {
                UpcomingEvents = cotizaciones,
                SeenIds = vistasIds
            };

            return View(model);
        }
    }

    public class NotificationViewModel
    {
        public List<Cotizacion> UpcomingEvents { get; set; } = new();
        public List<int> SeenIds { get; set; } = new();
        public int NewCount => UpcomingEvents.Count(e => !SeenIds.Contains(e.Id));
    }
}
