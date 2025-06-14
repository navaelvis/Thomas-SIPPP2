using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Poliestireno.Termoformado
{
    public partial class DTOBobinaUtilizadaDeMaquinaDePS
    {
        public int Id { get; set; }
        public string BobinaUtilizda { get; set; }
        public string FechaDeBobina { get; set; }
        public string TurnoDeBobina { get; set; }
        public string OperadorDeBobina { get; set; }
        public decimal Peso { get; set; }
    }
}
