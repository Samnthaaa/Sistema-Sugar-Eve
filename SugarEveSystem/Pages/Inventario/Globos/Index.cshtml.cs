using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SugarEveSystem.Data;
using SugarEveSystem.Models;

namespace SugarEveSystem.Pages.Inventario.Globos
{
    public class IndexModel : PageModel
    {
        private readonly SugarEveContext _context;

        public IndexModel(SugarEveContext context)
        {
            _context = context;
        }

        public IList<InventarioGlobo> Globos { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.InventarioGlobos
                .Include(g => g.InventarioItem)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                query = query.Where(s => (s.InventarioItem.Descripcion != null && s.InventarioItem.Descripcion.Contains(SearchString))
                                      || (s.InventarioItem.Codigo != null && s.InventarioItem.Codigo.Contains(SearchString)));
            }

            Globos = await query.ToListAsync();
        }

        public async Task<IActionResult> OnPostEliminarAsync(int? id)
        {
            if (id == null || _context.InventarioGlobos == null)
            {
                return NotFound();
            }

            var globo = await _context.InventarioGlobos.FindAsync(id);
            var inventarioItem = await _context.InventarioItems.FindAsync(id);

            if (globo != null)
            {
                _context.InventarioGlobos.Remove(globo);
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
