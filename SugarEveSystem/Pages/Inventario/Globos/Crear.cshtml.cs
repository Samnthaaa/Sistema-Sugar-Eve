using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SugarEveSystem.Data;
using SugarEveSystem.Models;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace SugarEveSystem.Pages.Inventario.Globos
{
    public class CrearModel : PageModel
    {
        private readonly SugarEveContext _context;

        public CrearModel(SugarEveContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InventarioItem BaseItem { get; set; } = new InventarioItem { Tipo = "Globo" };

        [BindProperty]
        public InventarioGlobo GloboDetalle { get; set; } = new InventarioGlobo();

        [BindProperty]
        public IFormFile? ImagenUpload { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || _context.InventarioItems == null || BaseItem == null)
            {
                ErrorMessage = "Por favor, complete todos los campos requeridos correctamente.";
                return Page();
            }

            try
            {
                // Force Tipo to be "Globo"
                BaseItem.Tipo = "Globo";
                
                // Handle Image Upload
                if (ImagenUpload != null && ImagenUpload.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImagenUpload.FileName);
                    var directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "inventario");
                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                    var filePath = Path.Combine(directoryPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImagenUpload.CopyToAsync(stream);
                    }
                    BaseItem.Foto = "/uploads/inventario/" + fileName;
                }

                // Add the base item first
                _context.InventarioItems.Add(BaseItem);
                await _context.SaveChangesAsync(); // We need the ID generated

                // Use the generated ID for the detail
                GloboDetalle.IdInventario = BaseItem.Id;
                _context.InventarioGlobos.Add(GloboDetalle);
                await _context.SaveChangesAsync();

                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ocurrió un error al guardar el globo: {ex.Message}";
                return Page();
            }
        }
    }
}
