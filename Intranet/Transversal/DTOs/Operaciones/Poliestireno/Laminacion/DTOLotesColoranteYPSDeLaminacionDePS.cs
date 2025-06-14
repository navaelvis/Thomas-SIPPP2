using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Poliestireno.Laminacion
{
    public partial class DTOLotesColoranteYPSDeLaminacionDePS
    {
        public int Id { get; set; }
        //public int IdLoteDeColorante { get; set; }
        public string LoteDeColorante { get; set; }
        public int EstibasDePS { get; set; }
        //public int IdLoteDePS { get; set; }
        public string LoteDePS { get; set; }
    }
}
