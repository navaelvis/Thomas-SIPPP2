using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno.Termoformado
{
    public partial class DTODesperdicioDeLaminacionDePP
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public decimal Peso { get; set; }
        public string Operador1 { get; set; }
        public string Operador2 { get; set; }
        public string Operador3 { get; set; }
    }
}
