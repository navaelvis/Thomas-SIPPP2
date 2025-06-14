using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Poliestireno.Empacado
{
    public partial class DTOCajasProducidasDeEmpacadorDePS
    {
        public int Id { get; set; }
        public string NombreDeEmpacador { get; set; }
        public string CodigoDeMaquina { get; set; }
        public string CodigoDeProducto { get; set; }
        public int CajasProducidas { get; set; }
        //public int? TotalCajas { get; set; }
    }
}
