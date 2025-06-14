using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Inventario
{
    public partial class DTOCartonBobinaDeIngenieroDeOperacionesDePP2
    {
        public int Id { get; set; }
        public string Ubicacion { get; set; }
        public int IdTipoDeCartonBobina { get; set; }
        public string CodigoDeCartonBobina { get; set; }
        public int IdLote { get; set; }
        public string NumeroDeLote { get; set; }
        public decimal Cantidad { get; set; }
    }
}