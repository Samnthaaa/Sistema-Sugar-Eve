using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SugarEveSystem.Models;
using SugarEveSystem.Data;

namespace SugarEveSystem.Pages.Inventario
{
    public class InventarioEditarModel : PageModel
    {
        private readonly IRepository<InventarioItem> _inventarioRepo;

        [BindProperty]
        public InventarioItem Item { get; set; }

        public string ErrorMessage { get; set; }

        public InventarioEditarModel(IRepository<InventarioItem> inventarioRepo)
        {
            _inventarioRepo = inventarioRepo;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Item = await _inventarioRepo.GetByIdAsync(id);

            if (Item == null)
            {
                return RedirectToPage("./Index");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                await _inventarioRepo.UpdateAsync(Item);
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al actualizar en la Base de Datos: {ex.Message}";
                return Page();
            }
        }
    }
}
