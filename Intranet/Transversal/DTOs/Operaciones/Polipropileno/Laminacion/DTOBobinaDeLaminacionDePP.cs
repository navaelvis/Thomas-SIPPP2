using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno.Laminacion
{
    public partial class DTOBobinaDeLaminacionDePP
    {
        public int Id { get; set; }
        public int NumeroDeBobina { get; set; }
        public string CodigoDeProducto { get; set; }
        public string HoraInicio { get; set; }
        public string HoraFin { get; set; }
        public decimal? Espesor1 { get; set; }
        public decimal? Espesor2 { get; set; }
        public decimal? Espesor3 { get; set; }
        public decimal? Espesor4 { get; set; }
        public decimal AnchoDeLamina { get; set; }
        public decimal VelocidadPromedio { get; set; }
        public decimal Diametro { get; set; }
        public string TiempoDeFabricacion { get; set; }
        public bool PNC { get; set; }
        public string CodigoDeBobina { get; set; }
    }
}
