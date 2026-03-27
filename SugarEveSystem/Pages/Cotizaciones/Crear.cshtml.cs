using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SugarEveSystem.Models;
using SugarEveSystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace SugarEveSystem.Pages.Cotizaciones
{
    public class CrearModel : PageModel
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

        public CrearModel(SugarEveContext context)
        {
            _context = context;
            // Set default date to today
            Cotizacion.FechaEvento = DateTime.Today;
            Cotizacion.Estado = "Pendiente";
        }

        public async Task OnGetAsync()
        {
            ListaServicios = await _context.Servicios.ToListAsync();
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
                Cotizacion.FechaCreacion = DateTime.Now;

                if (ServiciosSeleccionados != null && ServiciosSeleccionados.Any())
                {
                    Cotizacion.ServicioId = ServiciosSeleccionados.First();
                    foreach (var sId in ServiciosSeleccionados)
                    {
                        Cotizacion.Detalles.Add(new DetalleCotizacion { ServicioId = sId });
                    }
                }

                if (ImagenUpload != null && ImagenUpload.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImagenUpload.FileName);
                    var directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "cotizaciones");
                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                    var filePath = Path.Combine(directoryPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImagenUpload.CopyToAsync(stream);
                    }
                    Cotizacion.RutaImagen = "/uploads/cotizaciones/" + fileName;
                }

                _context.Cotizaciones.Add(Cotizacion);
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar en la Base de Datos: {ex.Message}";
                ListaServicios = await _context.Servicios.ToListAsync();
                return Page();
            }
        }
    }
}
