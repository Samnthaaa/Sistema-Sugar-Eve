using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.IO;
using SugarEveSystem.Models;
using SugarEveSystem.Data;

namespace SugarEveSystem.Pages.Cotizaciones
{
    public class EditarModel : PageModel
    {
        private readonly SugarEveContext _context;

        [BindProperty]
        public Cotizacion Cotizacion { get; set; } = new Cotizacion();

        public string ErrorMessage { get; set; }
        public List<Servicio> ListaServicios { get; set; }

        [BindProperty]
        public List<int> ServiciosSeleccionados { get; set; } = new List<int>();

        [BindProperty]
        public IFormFile? ImagenUpload { get; set; }

        public EditarModel(SugarEveContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Cotizacion = await _context.Cotizaciones
                .Include(c => c.Detalles)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (Cotizacion == null)
            {
                return NotFound();
            }

            ServiciosSeleccionados = Cotizacion.Detalles.Select(d => d.ServicioId ?? 0).Where(id => id > 0).ToList();
            if(!ServiciosSeleccionados.Any() && Cotizacion.ServicioId.HasValue) 
            {
                ServiciosSeleccionados.Add(Cotizacion.ServicioId.Value);
            }

            ListaServicios = await _context.Servicios.ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ListaServicios = await _context.Servicios.ToListAsync();
                return Page();
            }

            try
            {
                var cotizacionFromDb = await _context.Cotizaciones
                    .Include(c => c.Detalles)
                    .FirstOrDefaultAsync(c => c.Id == Cotizacion.Id);
                
                if (cotizacionFromDb == null) return NotFound();
                
                cotizacionFromDb.NombreCliente = Cotizacion.NombreCliente;
                cotizacionFromDb.Evento = Cotizacion.Evento;
                cotizacionFromDb.FechaEvento = Cotizacion.FechaEvento;
                cotizacionFromDb.Monto = Cotizacion.Monto;
                cotizacionFromDb.Estado = Cotizacion.Estado;
                cotizacionFromDb.Telefono1 = Cotizacion.Telefono1;
                cotizacionFromDb.Telefono2 = Cotizacion.Telefono2;
                cotizacionFromDb.Extras = Cotizacion.Extras;
                cotizacionFromDb.CostoExtras = Cotizacion.CostoExtras;

                // Preserve existing details that are still selected
                var existingDetails = cotizacionFromDb.Detalles.ToList();
                var selectedIds = ServiciosSeleccionados ?? new List<int>();

                // Remove details no longer selected
                foreach (var detail in existingDetails)
                {
                    if (!selectedIds.Contains(detail.ServicioId ?? 0))
                    {
                        _context.DetallesCotizacion.Remove(detail);
                    }
                }

                // Add or update details
                foreach (var sId in selectedIds)
                {
                    var existing = existingDetails.FirstOrDefault(d => d.ServicioId == sId);
                    if (existing == null)
                    {
                        cotizacionFromDb.Detalles.Add(new DetalleCotizacion { ServicioId = sId, CotizacionId = cotizacionFromDb.Id });
                    }
                    // If exists, we don't change anything (preserving Encargado, Hours, etc.)
                }

                if (selectedIds.Any())
                {
                    cotizacionFromDb.ServicioId = selectedIds.First();
                }
                else
                {
                    cotizacionFromDb.ServicioId = null;
                }

                if (ImagenUpload != null && ImagenUpload.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImagenUpload.FileName);
                    var directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "cotizaciones");
                    if (!Directory.Exists(directoryPath)) Directory.CreateDirectory(directoryPath);
                    var filePath = Path.Combine(directoryPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImagenUpload.CopyToAsync(stream);
                    }
                    if (!string.IsNullOrEmpty(cotizacionFromDb.RutaImagen))
                    {
                        var oldFile = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", cotizacionFromDb.RutaImagen.TrimStart('/'));
                        if (System.IO.File.Exists(oldFile)) System.IO.File.Delete(oldFile);
                    }
                    cotizacionFromDb.RutaImagen = "/uploads/cotizaciones/" + fileName;
                }

                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al actualizar en la base de datos: {ex.Message}";
                ListaServicios = await _context.Servicios.ToListAsync();
                return Page();
            }
        }
    }
}
