using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno.Termoformado
{
    public partial class DTOControlDePesoDeMaquinaDePP
    {
        public int IdPesoProm { get; set; }
        public int Pesaje { get; set; }
        public string CodigoDeProducto { get; set; }
        public string HoraDeMuestra { get; set; }
        public int VasosPorEstuche { get; set; }
        public decimal PesoDeCaja { get; set; }
        public string CodigoDeMaquina { get; set; }
        public int IdConteoDeVasos { get; set; }
    }
}
