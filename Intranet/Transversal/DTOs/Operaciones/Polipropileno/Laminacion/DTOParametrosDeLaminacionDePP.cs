using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno.Laminacion
{
    public partial class DTOParametrosDeLaminacionDePP
    {
        public string Entrada { get; set; }
        public string Cilindro { get; set; }
        public string Filtro { get; set; }
        public string Bomba { get; set; }
        public string Cabezal { get; set; }
        public string LabioTobera { get; set; }
        public decimal? Cilindro1 { get; set; }
        public decimal? Cilindro2 { get; set; }
        public decimal? Cilindro3 { get; set; }
    }
}
