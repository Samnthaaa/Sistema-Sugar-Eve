using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SugarEveSystem.Data;
using SugarEveSystem.Models;

namespace SugarEveSystem.Pages.Inventario.Flores
{
    public class CrearModel : PageModel
    {
        private readonly SugarEveContext _context;

        public CrearModel(SugarEveContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InventarioItem FlorItem { get; set; } = new InventarioItem { Tipo = "Flor" };

        [BindProperty]
        public InventarioFlor FlorDetalle { get; set; } = new InventarioFlor();

        [BindProperty]
        public IFormFile? ImagenUpload { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || _context.InventarioItems == null || FlorItem == null)
            {
                ErrorMessage = "Por favor, complete todos los campos requeridos correctamente.";
                return Page();
            }

            try
            {
                // Force Tipo
                FlorItem.Tipo = "Flor";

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
                    FlorItem.Foto = "/uploads/inventario/" + fileName;
                }

                _context.InventarioItems.Add(FlorItem);
                await _context.SaveChangesAsync();

                FlorDetalle.IdInventario = FlorItem.Id;
                _context.InventarioFlores.Add(FlorDetalle);
                await _context.SaveChangesAsync();

                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar: {ex.Message}";
                return Page();
            }
        }
    }
}
