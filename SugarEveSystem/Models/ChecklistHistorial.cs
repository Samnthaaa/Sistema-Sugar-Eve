using System;
using System.ComponentModel.DataAnnotations;

namespace SugarEveSystem.Models
{
    public class ChecklistHistorial
    {
        public int Id { get; set; }

        [Required]
        public int CotizacionId { get; set; }
        public Cotizacion? Cotizacion { get; set; }

        public int? ServicioId { get; set; }
        public Servicio? Servicio { get; set; }

        [Required]
        public DateTime FechaDescarga { get; set; }

        public string? Items { get; set; } // JSON
        public string? Extras { get; set; } // JSON

        [Required]
        public string Encargado { get; set; } = string.Empty;
    }
}
