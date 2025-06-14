using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno.Termoformado
{
    public partial class DTOParadaDeMaquinaDePP
    {
        public int Id { get; set; }
        public string CodigoDeMaquina { get; set; }
        public string HoraDeParada { get; set; }
        public string TiempoDeParada { get; set; }
        public string GrupoDeCausa { get; set; }
        public string Causa { get; set; }
        public string Observacion { get; set; }
    }
}
