using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SugarEveSystem.Models;
using SugarEveSystem.Data;

namespace SugarEveSystem.Pages.Inventario
{
    public class CrearModel : PageModel
    {
        private readonly IRepository<InventarioItem> _inventarioRepo;

        [BindProperty]
        public InventarioItem Item { get; set; } = new InventarioItem();

        public string ErrorMessage { get; set; }

        public CrearModel(IRepository<InventarioItem> inventarioRepo)
        {
            _inventarioRepo = inventarioRepo;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                await _inventarioRepo.AddAsync(Item);
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar en la Base de Datos: {ex.Message}";
                return Page();
            }
        }
    }
}
