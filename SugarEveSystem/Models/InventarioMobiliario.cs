using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SugarEveSystem.Models
{
    [Table("Inventario_Mobiliario")]
    public class InventarioMobiliario
    {
        [Key]
        [Column("id_inventario")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdInventario { get; set; }

        [MaxLength(100)]
        public string? Material { get; set; }

        [MaxLength(100)]
        public string? Dimensiones { get; set; }

        [MaxLength(50)]
        public string? Estilo { get; set; }

        [ForeignKey("IdInventario")]
        public InventarioItem? InventarioItem { get; set; }
    }
}
