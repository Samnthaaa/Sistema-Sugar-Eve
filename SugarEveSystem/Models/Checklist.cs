using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SugarEveSystem.Models
{
    [Table("Checklists")]
    public class Checklist
    {
        [Key]
        public int Id { get; set; }

        public int? ServicioId { get; set; }

        [MaxLength(100)]
        public string? Nombre { get; set; }

        [MaxLength(200)]
        public string? Descripcion { get; set; }

        [MaxLength(100)]
        public string? Categoria { get; set; }

        [ForeignKey("ServicioId")]
        public Servicio? Servicio { get; set; }
    }
}
