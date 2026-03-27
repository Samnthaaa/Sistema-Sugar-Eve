using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SugarEveSystem.Models;
using SugarEveSystem.Data;

namespace SugarEveSystem.Pages.Inventario
{
    public class IndexModel : PageModel
    {
        private readonly IRepository<InventarioItem> _inventarioRepo;
        
        public List<InventarioItem> Inventario { get; set; }

        public IndexModel(IRepository<InventarioItem> inventarioRepo)
        {
            _inventarioRepo = inventarioRepo;
        }

        public async Task OnGetAsync()
        {
            var dbItems = await _inventarioRepo.GetAllAsync();
            Inventario = dbItems.ToList();
        }

        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {
            var item = await _inventarioRepo.GetByIdAsync(id);
            if (item != null)
            {
                await _inventarioRepo.DeleteAsync(id);
            }
            return RedirectToPage();
        }
    }
}
