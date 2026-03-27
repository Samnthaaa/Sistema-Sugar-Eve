using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SugarEveSystem.Data;
using SugarEveSystem.Models;

namespace SugarEveSystem.Pages.Inventario.Insumos
{
    public class IndexModel : PageModel
    {
        private readonly SugarEveContext _context;

        public IndexModel(SugarEveContext context)
        {
            _context = context;
        }

        public IList<InventarioInsumo> Insumos { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.InventarioInsumos
                .Include(i => i.InventarioItem)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                query = query.Where(s => (s.InventarioItem != null && s.InventarioItem.Descripcion != null && s.InventarioItem.Descripcion.Contains(SearchString))
                                      || (s.InventarioItem != null && s.InventarioItem.Codigo != null && s.InventarioItem.Codigo.Contains(SearchString)));
            }

            Insumos = await query.ToListAsync();
        }

        public async Task<IActionResult> OnPostEliminarAsync(int? id)
        {
            if (id == null) return NotFound();

            var ins = await _context.InventarioInsumos.FindAsync(id);
            var item = await _context.InventarioItems.FindAsync(id);

            if (ins != null)
            {
                _context.InventarioInsumos.Remove(ins);
                if (item != null) _context.InventarioItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
