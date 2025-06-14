using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Inventario
{
    public partial class DTOBobinaDeIngenieroDeOperacionesDePP2
    {
        public int Id { get; set; }
        public int IdTipoDeBobina { get; set; }
        public string CodigoDeBobina { get; set; }
        public int IdLote { get; set; }
        public string NumeroDeLote { get; set; }
        public decimal Cantidad { get; set; }
    }
}