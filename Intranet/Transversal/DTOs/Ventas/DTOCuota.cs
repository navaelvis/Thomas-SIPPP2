using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Ventas
{
    public partial class DTOCuota
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public int Volumen { get; set; }
        public int Activacion { get; set; }
    }
}
