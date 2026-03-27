using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SugarEveSystem.Data;
using SugarEveSystem.Models;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace SugarEveSystem.Pages.Inventario.Globos
{
    public class EditarModel : PageModel
    {
        private readonly SugarEveContext _context;

        public EditarModel(SugarEveContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InventarioItem BaseItem { get; set; } = default!;

        [BindProperty]
        public InventarioGlobo GloboDetalle { get; set; } = default!;

        [BindProperty]
        public IFormFile? ImagenUpload { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null || _context.InventarioGlobos == null)
            {
                return NotFound();
            }

            var baseItem = await _context.InventarioItems.FirstOrDefaultAsync(m => m.Id == id);
            var globoDetalle = await _context.InventarioGlobos.FirstOrDefaultAsync(m => m.IdInventario == id);

            if (baseItem == null || globoDetalle == null)
            {
                return NotFound();
            }

            BaseItem = baseItem;
            GloboDetalle = globoDetalle;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Por favor, revise los datos ingresados.";
                return Page();
            }

            // Handle Image Update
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

            _context.Attach(BaseItem).State = EntityState.Modified;
            _context.Attach(GloboDetalle).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InventarioExists(BaseItem.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al actualizar: {ex.Message}";
                return Page();
            }

            return RedirectToPage("./Index");
        }

        private bool InventarioExists(int id)
        {
            return _context.InventarioItems.Any(e => e.Id == id);
        }
    }
}
