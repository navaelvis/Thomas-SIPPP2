using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno.Termoformado
{
    public partial class DTOCajasSelladasDePP
    {
        public int IdMaquina { get; set; }
        public string CodigoDeMaquina { get; set; }
        public int IdProducto { get; set; }
        public string CodigoDeProducto { get; set; }
        public int CajasSelladas { get; set; }
    }
}
