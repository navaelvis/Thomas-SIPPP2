using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno.Laminacion
{
    public partial class DTOLotesDeMateriaPrimaDeLaminacionDePP
    {
        public int Id { get; set; }
        public string NumeroDeLote { get; set; }
        public decimal SacosPorcentaje { get; set; }
        public string CodigoTipoDeMateriaPrima { get; set; }
        public string TipoDeMateriaPrima { get; set; }
        public string Operador1 { get; set; }
        public string Operador2 { get; set; }
        public string Operador3 { get; set; }
    }
}
