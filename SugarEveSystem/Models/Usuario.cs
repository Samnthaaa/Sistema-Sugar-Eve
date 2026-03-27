using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SugarEveSystem.Models
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string? Nombre { get; set; }

        [MaxLength(200)]
        public string? Password { get; set; }

        [MaxLength(50)]
        public string? Rol { get; set; }
    }
}
