using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SugarEveSystem.Data;
using SugarEveSystem.Models;

namespace SugarEveSystem.Pages.Inventario.Mobiliario
{
    public class EditarModel : PageModel
    {
        private readonly SugarEveContext _context;

        public EditarModel(SugarEveContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InventarioItem MobItem { get; set; } = default!;

        [BindProperty]
        public InventarioMobiliario MobDetalle { get; set; } = default!;

        [BindProperty]
        public IFormFile? ImagenUpload { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            MobItem = await _context.InventarioItems.FirstOrDefaultAsync(m => m.Id == id);
            MobDetalle = await _context.InventarioMobiliarios.FirstOrDefaultAsync(m => m.IdInventario == id);

            if (MobItem == null || MobDetalle == null) return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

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

            _context.Attach(MobItem).State = EntityState.Modified;
            _context.Attach(MobDetalle).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}";
                return Page();
            }

            return RedirectToPage("./Index");
        }
    }
}
