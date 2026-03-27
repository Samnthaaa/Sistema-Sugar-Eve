using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SugarEveSystem.Models
{
    [Table("Inventario_Flores")]
    public class InventarioFlor
    {
        [Key]
        [Column("id_inventario")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdInventario { get; set; }

        [MaxLength(50)]
        public string? Color { get; set; }

        [MaxLength(100)]
        public string? Variedad { get; set; }

        [MaxLength(50)]
        public string? Tipo { get; set; } // Natural / Artificial

        [ForeignKey("IdInventario")]
        public InventarioItem? InventarioItem { get; set; }
    }
}
