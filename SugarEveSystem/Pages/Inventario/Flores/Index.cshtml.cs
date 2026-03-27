using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SugarEveSystem.Data;
using SugarEveSystem.Models;

namespace SugarEveSystem.Pages.Inventario.Flores
{
    public class IndexModel : PageModel
    {
        private readonly SugarEveContext _context;

        public IndexModel(SugarEveContext context)
        {
            _context = context;
        }

        public IList<InventarioFlor> Flores { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.InventarioFlores
                .Include(f => f.InventarioItem)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                query = query.Where(s => (s.InventarioItem != null && s.InventarioItem.Descripcion != null && s.InventarioItem.Descripcion.Contains(SearchString))
                                      || (s.InventarioItem != null && s.InventarioItem.Codigo != null && s.InventarioItem.Codigo.Contains(SearchString)));
            }

            Flores = await query.ToListAsync();
        }

        public async Task<IActionResult> OnPostEliminarAsync(int? id)
        {
            if (id == null || _context.InventarioFlores == null)
            {
                return NotFound();
            }

            var flor = await _context.InventarioFlores.FindAsync(id);
            var inventarioItem = await _context.InventarioItems.FindAsync(id);

            if (flor != null)
            {
                _context.InventarioFlores.Remove(flor);
                if (inventarioItem != null)
                {
                    _context.InventarioItems.Remove(inventarioItem);
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
