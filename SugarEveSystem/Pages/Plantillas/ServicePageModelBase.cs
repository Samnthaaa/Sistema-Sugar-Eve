using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SugarEveSystem.Data;
using SugarEveSystem.Models;
using SugarEveSystem.Services;
using System.Text.Json;

namespace SugarEveSystem.Pages.Plantillas
{
    public abstract class ServicePageModelBase : PageModel
    {
        protected readonly SugarEveContext _context;
        protected readonly PdfService _pdfService;
        protected readonly IWebHostEnvironment _env;

        public List<Checklist> Servicios { get; set; } = new();
        public List<Cotizacion> Cotizaciones { get; set; } = new();
        public List<Cotizacion> ProximosEventos { get; set; } = new();
        
        public abstract string Tipo { get; }
        public abstract string Titulo { get; }
        public abstract string Descripcion { get; }
        public abstract string Icono { get; }

        protected ServicePageModelBase(SugarEveContext context, PdfService pdfService, IWebHostEnvironment env)
        {
            _context = context;
            _pdfService = pdfService;
            _env = env;
        }

        public virtual async Task OnGetAsync()
        {
            // Cargar la lista de items base (plantilla)
            Servicios = await _context.Checklists
                .Include(c => c.Servicio)
                .Where(c => c.Servicio != null && (c.Servicio.Nombre.Replace(" ", "").Replace("de", "").Contains(Tipo) || c.Servicio.Nombre.Contains(Tipo)))
                .OrderBy(c => c.Categoria)
                .ToListAsync();

            // Cargar todas las cotizaciones del servicio
            Cotizaciones = await _context.Cotizaciones
                .Include(c => c.Detalles)
                    .ThenInclude(d => d.Servicio)
                .Where(c => c.Detalles.Any(d => d.Servicio != null && (d.Servicio.Nombre.Replace(" ", "").Replace("de", "").Contains(Tipo) || d.Servicio.Nombre.Contains(Tipo))))
                .OrderByDescending(c => c.FechaEvento)
                .ToListAsync();

            // Cargar eventos de la próxima semana (Próximos 7 días)
            var hoy = DateTime.Today;
            var proximaSemana = hoy.AddDays(7);
            
            ProximosEventos = await _context.Cotizaciones
                .Include(c => c.Detalles)
                    .ThenInclude(d => d.Servicio)
                .Where(c => c.FechaEvento >= hoy && c.FechaEvento <= proximaSemana)
                .Where(c => c.Detalles.Any(d => d.Servicio != null && (d.Servicio.Nombre.Replace(" ", "").Replace("de", "").Contains(Tipo) || d.Servicio.Nombre.Contains(Tipo))))
                .OrderBy(c => c.FechaEvento)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAgregarItemBaseAsync(string nombre, string categoria)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return RedirectToPage();

            var servicio = await _context.Servicios
                .FirstOrDefaultAsync(s => s.Nombre.Replace(" ", "").Replace("de", "").Contains(Tipo) || s.Nombre.Contains(Tipo));

            if (servicio != null)
            {
                _context.Checklists.Add(new Checklist
                {
                    Nombre = nombre,
                    Categoria = categoria ?? "GENERAL",
                    ServicioId = servicio.Id
                });
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEliminarItemBaseAsync(int itemId)
        {
            var item = await _context.Checklists.FindAsync(itemId);
            if (item != null)
            {
                _context.Checklists.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}
