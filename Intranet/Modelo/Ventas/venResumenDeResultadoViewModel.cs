using System.Collections.Generic;
using Transversal.DTOs.Ventas;

namespace Modelo.Ventas
{
    public partial class venResumenDeResultadoViewModel
    {
        public int Ano { get; set; }
        public string Mes { get; set; }
        public int DiasHabiles { get; set; }
        public int DiasTranscurridos { get; set; }
        public int TotalCuota { get; set; }
        public int TotalCumplimiento { get; set; }
        public List<DTOResumenDeResultado> Resultado { get; set; }
    }
}
