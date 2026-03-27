using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SugarEveSystem.Models
{
    [Table("Inventario_Globos")]
    public class InventarioGlobo
    {
        [Key]
        [Column("id_inventario")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdInventario { get; set; }

        [MaxLength(50)]
        public string? Color { get; set; }

        [MaxLength(50)]
        public string? Tamano { get; set; }

        [MaxLength(50)]
        public string? Marca { get; set; }

        [ForeignKey("IdInventario")]
        public InventarioItem? InventarioItem { get; set; }
    }
}
