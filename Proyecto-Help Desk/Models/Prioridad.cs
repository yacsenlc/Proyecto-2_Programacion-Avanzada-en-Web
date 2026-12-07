using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Proyecto_Help_Desk.Models
{
    public class Prioridad
    {
        [Key]
        public int IdPrioridad { get; set; }

        [Required]
        [StringLength(60)]
        public string Alta { get; set; }

        [StringLength(200)]
        public string Media { get; set; }
        [StringLength(200)]
        public string Baja { get; set; }

        public virtual ICollection<Ticket> Tickets { get; set; }
    }

}
