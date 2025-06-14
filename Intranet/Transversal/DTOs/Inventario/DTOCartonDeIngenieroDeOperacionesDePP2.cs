using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Inventario
{
    public partial class DTOCartonDeIngenieroDeOperacionesDePP2
    {
        public int Id { get; set; }
        public int IdTipoDeCarton { get; set; }
        public string CodigoDeCarton { get; set; }
        public int IdLote { get; set; }
        public string NumeroDeLote { get; set; }
        public decimal Cantidad { get; set; }
    }
}