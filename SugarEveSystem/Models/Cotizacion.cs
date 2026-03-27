using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SugarEveSystem.Models
{
    [Table("Cotizaciones")]
    public class Cotizacion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string NombreCliente { get; set; }

        [MaxLength(100)]
        public string? Evento { get; set; }

        public int? ServicioId { get; set; }

        public DateTime? FechaEvento { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Monto { get; set; }

        [MaxLength(50)]
        public string? Estado { get; set; }

        public DateTime? FechaCreacion { get; set; }

        [MaxLength(20)]
        public string? Telefono1 { get; set; }

        [MaxLength(20)]
        public string? Telefono2 { get; set; }

        [MaxLength(255)]
        public string? RutaImagen { get; set; }

        public string? Extras { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? CostoExtras { get; set; }

        [ForeignKey("ServicioId")]
        public Servicio? Servicio { get; set; }

        public ICollection<DetalleCotizacion> Detalles { get; set; } = new List<DetalleCotizacion>();

        [NotMapped]
        public int? DiasRestantes => FechaEvento.HasValue ? (FechaEvento.Value.Date - DateTime.Today).Days : null;

        [NotMapped]
        public bool EsUrgente => DiasRestantes.HasValue && DiasRestantes.Value >= 0 && DiasRestantes.Value <= 3;

        [NotMapped]
        public bool EsProximo => DiasRestantes.HasValue && DiasRestantes.Value > 3 && DiasRestantes.Value <= 7;
    }
}
