using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SugarEveSystem.Models
{
    [Table("Servicios")]
    public class Servicio
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string? Nombre { get; set; }

        [MaxLength(200)]
        public string? Descripcion { get; set; }

        [MaxLength(100)]
        public string? Icono { get; set; }

        public ICollection<Checklist> Checklists { get; set; } = new List<Checklist>();
        public ICollection<Cotizacion> Cotizaciones { get; set; } = new List<Cotizacion>();
        public ICollection<DetalleCotizacion> DetallesCotizacion { get; set; } = new List<DetalleCotizacion>();
    }
}
