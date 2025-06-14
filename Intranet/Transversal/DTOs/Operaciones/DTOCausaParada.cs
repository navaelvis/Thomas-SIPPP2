using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones
{
    public partial class DTOCausaParada
    {
        public int Id { get; set; }
        public string CodigoCausaParada { get; set; }
        public int? IdGrupoCausaParada { get; set; }
        public string CodigoGrupoCausaParada { get; set; }
        public int? IdSubGrupoCausaParada { get; set; }
        public string CodigoSubGrupoCausaParada { get; set; }
    }
}
