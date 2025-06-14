using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno.Termoformado
{
    public partial class DTOBobinaUtilizadaDeMaquinaDePP
    {
        public int Id { get; set; }
        public string NumeroDeBobina { get; set; }
        public string FechaDeBobina { get; set; }
        public decimal AnchoDeLamina { get; set; }
        public decimal EspesorPromedio { get; set; }
        public string NombreDeOperadorDeBobina { get; set; }
        public decimal Diametro { get; set; }
        public bool PNC { get; set; }
        public string Operador1 { get; set; }
        public string Operador2 { get; set; }
        public string Operador3 { get; set; }
        public string HoraDeRollo { get; set; }
        public string ProduccionDeRollo { get; set; }
        public string HoraDeParada { get; set; }
        public string TiempoDeParada { get; set; }
        public bool ContinuacionDeBobina { get; set; }
        public bool FinDeLamina { get; set; }
        public bool CambioPorDefecto { get; set; }
        public bool Concesion { get; set; }
    }
}
