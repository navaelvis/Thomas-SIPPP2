using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno2.Termoformado
{
    public partial class DTOPesoPromedioIngenieroDeOperacionesDePP2
    {
        public int Id { get; set; }
        public int Pesaje { get; set; }
        public int IdProducto { get; set; }
        public string CodigoDeProducto { get; set; }
        public string HoraDeMuestra { get; set; }
        public int VasosPorEstuche { get; set; }
        public decimal PesoDeEstuche { get; set; }
        public decimal PesoDeCaja { get; set; }
    }
}