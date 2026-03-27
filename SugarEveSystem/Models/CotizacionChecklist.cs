using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SugarEveSystem.Models
{
    public class CotizacionChecklist
    {
        [Key]
        public int Id { get; set; }

        public int CotizacionId { get; set; }
        [ForeignKey("CotizacionId")]
        public Cotizacion Cotizacion { get; set; }

        public int? ChecklistId { get; set; }
        [ForeignKey("ChecklistId")]
        public Checklist? Checklist { get; set; }

        public string? NombrePersonalizado { get; set; }
        public int? ServicioId { get; set; }

        public bool EstaSeleccionado { get; set; } = true;
    }
}
