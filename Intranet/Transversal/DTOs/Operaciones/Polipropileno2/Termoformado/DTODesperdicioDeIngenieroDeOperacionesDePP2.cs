using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno2.Termoformado
{
    public partial class DTODesperdicioDeIngenieroDeOperacionesDePP2
    {
        public decimal? DesperdicioKgDeMateriaPrimaLamina { get; set; }
        public decimal? DesperdicioKgDeMateriaPrimaVasos { get; set; }
        public decimal? DesperdicioKgDeMateriaPrimaTorta { get; set; }
        public decimal? DesperdicioKgDeEmpaqueBobina { get; set; }
        public decimal? DesperdicioKgDeEmpaqueMalo { get; set; }
        public decimal? DesperdicioCartonesManejoInterno { get; set; }
        public decimal? InsumosNoConformeCartonesDespegado { get; set; }
        public decimal? InsumosNoConformeCartonesDecolorado { get; set; }
        public decimal? InsumosNoConformeCartonesNumeroDeLote { get; set; }
        public decimal? InsumosNoConformeBobinaCantidad { get; set; }
        public decimal? InsumosNoConformeBobinaPeso { get; set; }
        public decimal? InsumosNoConformeBobinaNumeroDeLote { get; set; }
        public bool InsumosNoConformeBobinaOtraBobina { get; set; }
    }
}