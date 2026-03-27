using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SugarEveSystem.Models
{
    [Table("Inventario_Insumos")]
    public class InventarioInsumo
    {
        [Key]
        [Column("id_inventario")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdInventario { get; set; }

        [MaxLength(50)]
        public string? UnidadMedida { get; set; } // Kg, L, Pieza, etc.

        [MaxLength(100)]
        public string? CategoriaInsumo { get; set; }

        [ForeignKey("IdInventario")]
        public InventarioItem? InventarioItem { get; set; }
    }
}
