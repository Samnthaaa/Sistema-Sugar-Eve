using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SugarEveSystem.Models;
using SugarEveSystem.Data;
using SugarEveSystem.Services;
using System.Linq;
using System.Text.Json;

namespace SugarEveSystem.Pages.Cotizaciones
{
    public class VerChecklistsModel : PageModel
    {
        private readonly SugarEveContext _context;
        private readonly PdfService _pdfService;

        public VerChecklistsModel(SugarEveContext context, PdfService pdfService)
        {
            _context = context;
            _pdfService = pdfService;
        }

        public Cotizacion Cotizacion { get; set; }
        public List<CotizacionChecklist> ItemsSeleccionados { get; set; } = new();
        public List<Servicio> ServiciosEnCotizacion { get; set; } = new();
        public int? CurrentServicioId { get; set; }
        public string? EncargadoActual { get; set; }
        public string? HoraLlegadaActual { get; set; }
        public string? HoraEventoActual { get; set; }
        public string? HoraRetiroActual { get; set; }

        [BindProperty]
        public string? NuevoExtraNombre { get; set; }

        public bool EditMode { get; set; }

        public async Task<IActionResult> OnGetAsync(int id, int? servicioId, bool edit = false)
        {
            EditMode = edit;
            Cotizacion = await _context.Cotizaciones
                .Include(c => c.Detalles)
                    .ThenInclude(d => d.Servicio)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (Cotizacion == null) return NotFound();

            CurrentServicioId = servicioId;
            ServiciosEnCotizacion = Cotizacion.Detalles
                .Select(d => d.Servicio)
                .Where(s => s != null)
                .DistinctBy(s => s.Id)
                .Cast<Servicio>()
                .ToList();

            if (servicioId.HasValue)
            {
                var detalle = Cotizacion.Detalles.FirstOrDefault(d => d.ServicioId == servicioId.Value);
                if (detalle != null)
                {
                    EncargadoActual = detalle.EncargadoChecklist;
                    HoraLlegadaActual = detalle.HoraLlegada;
                    HoraEventoActual = detalle.HoraEvento;
                    HoraRetiroActual = detalle.HoraRetiro;
                }
            }

            // Sincronización Robusta: Asegurar que cada servicio tenga sus ítems base
            var serviceIds = ServiciosEnCotizacion.Select(s => s.Id).ToList();
            var itemsBaseNeeded = await _context.Checklists
                .Where(c => c.ServicioId.HasValue && serviceIds.Contains(c.ServicioId.Value))
                .ToListAsync();

            var itemsActuales = await _context.CotizacionChecklists
                .Where(cc => cc.CotizacionId == id)
                .ToListAsync();

            bool cambios = false;
            foreach (var itemBase in itemsBaseNeeded)
            {
                if (!itemsActuales.Any(cc => cc.ChecklistId == itemBase.Id))
                {
                    _context.CotizacionChecklists.Add(new CotizacionChecklist
                    {
                        CotizacionId = id,
                        ChecklistId = itemBase.Id,
                        ServicioId = itemBase.ServicioId,
                        EstaSeleccionado = true
                    });
                    cambios = true;
                }
            }

            // Reparar ServicioId si falta en los existentes
            foreach (var item in itemsActuales.Where(i => i.ServicioId == null && i.ChecklistId != null))
            {
                var baseRef = itemsBaseNeeded.FirstOrDefault(b => b.Id == item.ChecklistId);
                if (baseRef != null)
                {
                    item.ServicioId = baseRef.ServicioId;
                    cambios = true;
                }
            }

            if (cambios) await _context.SaveChangesAsync();

            // Cargar items finales filtrados
            ItemsSeleccionados = await _context.CotizacionChecklists
                .Include(cc => cc.Checklist)
                .Where(cc => cc.CotizacionId == id)
                .ToListAsync();

            if (servicioId.HasValue)
            {
                ItemsSeleccionados = ItemsSeleccionados
                    .Where(cc => cc.ServicioId == servicioId.Value)
                    .ToList();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostGuardarDetallesChecklistAsync(int id, int? servicioId, string? encargado, string? horaLlegada, string? horaEvento, string? horaRetiro)
        {
            var detalle = await _context.DetallesCotizacion
                .FirstOrDefaultAsync(d => d.CotizacionId == id && d.ServicioId == servicioId);
            
            if (detalle != null)
            {
                detalle.EncargadoChecklist = encargado;
                detalle.HoraLlegada = horaLlegada;
                detalle.HoraEvento = horaEvento;
                detalle.HoraRetiro = horaRetiro;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage(new { id = id, servicioId = servicioId });
        }

        public async Task<IActionResult> OnPostGuardarEncargadoAsync(int id, int? servicioId, string? encargado)
        {
            var detalle = await _context.DetallesCotizacion
                .FirstOrDefaultAsync(d => d.CotizacionId == id && d.ServicioId == servicioId);
            
            if (detalle != null)
            {
                detalle.EncargadoChecklist = encargado;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage(new { id = id, servicioId = servicioId });
        }

        public async Task<IActionResult> OnPostAgregarExtraAsync(int id, int? servicioId)
        {
            if (!string.IsNullOrWhiteSpace(NuevoExtraNombre))
            {
                _context.CotizacionChecklists.Add(new CotizacionChecklist
                {
                    CotizacionId = id,
                    ServicioId = servicioId,
                    NombrePersonalizado = NuevoExtraNombre,
                    EstaSeleccionado = true
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToPage(new { id = id, servicioId = servicioId });
        }

        public async Task<IActionResult> OnPostToggleItemAsync(int id, int itemId, bool status, int? servicioId)
        {
            var item = await _context.CotizacionChecklists.FindAsync(itemId);
            if (item != null)
            {
                item.EstaSeleccionado = status;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage(new { id = id, servicioId = servicioId });
        }

        public async Task<IActionResult> OnPostEliminarExtraAsync(int id, int itemId, int? servicioId)
        {
            var item = await _context.CotizacionChecklists.FindAsync(itemId);
            if (item != null && item.ChecklistId == null)
            {
                _context.CotizacionChecklists.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage(new { id = id, servicioId = servicioId });
        }

        public async Task<IActionResult> OnPostGenerarPdfAsync(int id, int? servicioId)
        {
            var cotizacion = await _context.Cotizaciones
                .Include(c => c.Detalles).ThenInclude(d => d.Servicio)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cotizacion == null) return NotFound();

            var detalle = cotizacion.Detalles.FirstOrDefault(d => d.ServicioId == servicioId);
            if (detalle == null) return NotFound();

            if (string.IsNullOrWhiteSpace(detalle.EncargadoChecklist))
            {
                TempData["Error"] = "El encargado es obligatorio para imprimir el checklist.";
                return RedirectToPage(new { id = id, servicioId = servicioId });
            }

            var items = await _context.CotizacionChecklists
                .Include(cc => cc.Checklist).ThenInclude(c => c.Servicio)
                .Where(cc => cc.CotizacionId == id && cc.EstaSeleccionado)
                .ToListAsync();

            if (servicioId.HasValue)
            {
                items = items.Where(cc => cc.ServicioId == servicioId.Value).ToList();
            }

            var servActual = cotizacion.Detalles.FirstOrDefault(d => d.ServicioId == servicioId)?.Servicio;
            var titulo = servActual != null 
                ? servActual.Nombre 
                : "General";

            var itemsStr = items
                .Select(i => i.ChecklistId.HasValue ? i.Checklist?.Nombre : i.NombrePersonalizado)
                .Where(n => !string.IsNullOrEmpty(n))
                .Cast<string>()
                .ToList();

            var extrasStr = cotizacion.Extras?.Split('\n').Where(s => !string.IsNullOrWhiteSpace(s)).ToList() ?? new List<string>();

            var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "logo.png");

            var pdfBytes = _pdfService.GenerateChecklistPdf(
                titulo: titulo, 
                evento: cotizacion.NombreCliente + " - " + cotizacion.Evento,
                fecha: cotizacion.FechaEvento?.ToString("dd/MM/yyyy") ?? "N/A",
                hrLlegada: detalle.HoraLlegada ?? "N/A", 
                hrEvento: detalle.HoraEvento ?? "N/A", 
                hrRetiro: detalle.HoraRetiro ?? "N/A",
                encargado: detalle.EncargadoChecklist ?? "N/A",
                items: itemsStr, 
                extras: extrasStr, 
                logoPath: logoPath);

            // Guardar Historial de Descarga
            try
            {
                var historial = new ChecklistHistorial
                {
                    CotizacionId = id,
                    ServicioId = servicioId,
                    FechaDescarga = DateTime.Now,
                    Items = JsonSerializer.Serialize(itemsStr),
                    Extras = JsonSerializer.Serialize(extrasStr),
                    Encargado = detalle.EncargadoChecklist ?? "N/A"
                };
                _context.ChecklistHistoriales.Add(historial);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al guardar historial: {ex.Message}");
            }

            return File(pdfBytes, "application/pdf", $"Checklist_{cotizacion.NombreCliente}_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}
