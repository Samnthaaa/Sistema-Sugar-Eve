using System;
using System.ComponentModel.DataAnnotations;

namespace SugarEveSystem.Models
{
    public class NotificacionLeida
    {
        [Key]
        public int Id { get; set; }
        public int CotizacionId { get; set; }
        public DateTime FechaVisto { get; set; }
    }
}
