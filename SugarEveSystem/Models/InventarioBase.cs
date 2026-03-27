using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SugarEveSystem.Models
{
    [Table("Inventario_Bases")]
    public class InventarioBase
    {
        [Key]
        [Column("id_inventario")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdInventario { get; set; }

        [MaxLength(50)]
        public string? Material { get; set; }

        [MaxLength(50)]
        public string? TipoForma { get; set; }

        [ForeignKey("IdInventario")]
        public InventarioItem? InventarioItem { get; set; }
    }
}
