using System;

namespace Transversal.DTOs.Operaciones
{
    public partial class DTOBobinaUtilizada
    {
        public DateTime FechaDeFabricacion { get; set; }
        public int NumeroDeBobina { get; set; }
        public string TurnoDeFabricacion { get; set; }
        public string Operador { get; set; }
        public decimal? PesoDeCaja { get; set; }
    }
}