using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SugarEveSystem.Data;
using SugarEveSystem.Models;

namespace SugarEveSystem.Pages.Inventario.Mobiliario
{
    public class CrearModel : PageModel
    {
        private readonly SugarEveContext _context;

        public CrearModel(SugarEveContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InventarioItem MobItem { get; set; } = new InventarioItem { Tipo = "Mobiliario", Icono = "fas fa-couch" };

        [BindProperty]
        public InventarioMobiliario MobDetalle { get; set; } = new InventarioMobiliario();

        [BindProperty]
        public IFormFile? ImagenUpload { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || _context.InventarioItems == null || MobItem == null)
            {
                ErrorMessage = "Complete los campos requeridos.";
                return Page();
            }

            try
            {
                MobItem.Tipo = "Mobiliario";
                
                if (ImagenUpload != null && ImagenUpload.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImagenUpload.FileName);
                    var directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "inventario");
                    if (!Directory.Exists(directoryPath)) Directory.CreateDirectory(directoryPath);
                    
                    var filePath = Path.Combine(directoryPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImagenUpload.CopyToAsync(stream);
                    }
                    MobItem.Foto = "/uploads/inventario/" + fileName;
                }

                _context.InventarioItems.Add(MobItem);
                await _context.SaveChangesAsync();

                MobDetalle.IdInventario = MobItem.Id;
                _context.InventarioMobiliarios.Add(MobDetalle);
                await _context.SaveChangesAsync();

                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}";
                return Page();
            }
        }
    }
}
