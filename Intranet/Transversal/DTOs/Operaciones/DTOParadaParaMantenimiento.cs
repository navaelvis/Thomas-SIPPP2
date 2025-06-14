using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones
{
    public partial class DTOParadaParaMantenimiento
    {
        public string Planta { get; set; }
        public DateTime Fecha { get; set; }
        public string Maquina { get; set; }
        public string CausaParada { get; set; }
        public double? TiempoParada { get; set; }
        public DateTime? HoraParada { get; set; }
    }
}
