using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SugarEveSystem.Models
{
    [Table("DetalleCotizacion")]
    public class DetalleCotizacion
    {
        [Key]
        public int Id { get; set; }

        public int? CotizacionId { get; set; }

        public int? ServicioId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Precio { get; set; }

        public string? EncargadoChecklist { get; set; }
        public string? HoraLlegada { get; set; }
        public string? HoraEvento { get; set; }
        public string? HoraRetiro { get; set; }

        [ForeignKey("CotizacionId")]
        public Cotizacion? Cotizacion { get; set; }

        [ForeignKey("ServicioId")]
        public Servicio? Servicio { get; set; }
    }
}
