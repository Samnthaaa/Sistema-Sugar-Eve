using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SugarEveSystem.Models
{
    [Table("Inventario")]
    public class InventarioItem
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(20)]
        public string? Codigo { get; set; }

        [MaxLength(200)]
        public string? Descripcion { get; set; }

        [MaxLength(50)]
        public string? Tipo { get; set; }

        public int? Cantidad { get; set; }

        [MaxLength(200)]
        public string? Foto { get; set; }

        [MaxLength(50)]
        public string? Icono { get; set; }

        public InventarioGlobo? GloboDetalle { get; set; }
        public InventarioBase? BaseDetalle { get; set; }
        public InventarioFlor? FlorDetalle { get; set; }
        public InventarioMobiliario? MobiliarioDetalle { get; set; }
        public InventarioInsumo? InsumoDetalle { get; set; }
    }
}
