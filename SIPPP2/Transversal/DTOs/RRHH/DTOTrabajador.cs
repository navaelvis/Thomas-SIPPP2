using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.RRHH
{
    public class DTOTrabajador
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int? IdPlanta { get; set; }
        public int? IdRol { get; set; }
    }
}
