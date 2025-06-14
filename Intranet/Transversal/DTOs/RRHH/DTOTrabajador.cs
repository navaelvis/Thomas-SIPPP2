using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.RRHH
{
    public partial class DTOTrabajador
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int? IdPlanta { get; set; }
        public int? IdRol { get; set; }
        public bool Activo { get; set; }
        public DateTime? FechaDesactivacion { get; set; }
    }
}
