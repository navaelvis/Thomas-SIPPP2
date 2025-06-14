using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno2.Laminacion
{
    public partial class DTOMuestrasDeLaminaDeOperadorDeLineaDePP2
    {
        public int Id { get; set; }
        public string HoraDeMuestra { get; set; }
        public decimal Espesor1 { get; set; }
        public decimal Espesor2 { get; set; }
        public decimal Ancho { get; set; }
    }
}
