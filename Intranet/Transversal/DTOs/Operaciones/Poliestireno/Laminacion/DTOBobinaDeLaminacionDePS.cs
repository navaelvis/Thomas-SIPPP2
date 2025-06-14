using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Poliestireno.Laminacion
{
    public partial class DTOBobinaDeLaminacionDePS
    {
        public int NumeroDeBobina { get; set; }
        public string CodigoDeProducto { get; set; }
        public string HoraInicio { get; set; }
        public string HoraFin { get; set; }
        public decimal AnchoDeLamina { get; set; }
        public decimal? PesoDeBobina { get; set; }
        public decimal? Muestra1EspesorDeLaminaExtremoIzq { get; set; }
        public decimal? Muestra1EspesorDeLaminaCentro { get; set; }
        public decimal? Muestra1EspesorDeLaminaExtremoDer { get; set; }
        public decimal? Muestra2EspesorDeLaminaExtremoIzq { get; set; }
        public decimal? Muestra2EspesorDeLaminaCentro { get; set; }
        public decimal? Muestra2EspesorDeLaminaExtremoDer { get; set; }
        public decimal? Muestra3EspesorDeLaminaExtremoIzq { get; set; }
        public decimal? Muestra3EspesorDeLaminaCentro { get; set; }
        public decimal? Muestra3EspesorDeLaminaExtremoDer { get; set; }
        public string CodigoDeBobina { get; set; }
    }
}
