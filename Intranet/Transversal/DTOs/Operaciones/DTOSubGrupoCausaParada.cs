using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones
{
    public partial class DTOSubGrupoCausaParada
    {
        public int Id { get; set; }
        public string CodigoSubGrupoCausaParada { get; set; }
        public int? IdGrupoCausaParada { get; set; }
    }
}
