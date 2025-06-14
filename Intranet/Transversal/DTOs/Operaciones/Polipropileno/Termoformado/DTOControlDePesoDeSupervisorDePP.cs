using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno.Termoformado
{
    public partial class DTOControlDePesoDeSupervisorDePP
    {
        public int Id { get; set; }
        public string CodigoDeProducto { get; set; }
        public string CodigoDeMaquina { get; set; }
        public decimal? Peso1 { get; set; }
        public decimal? Peso2 { get; set; }
        public decimal? Peso3 { get; set; }
        public decimal? Peso4 { get; set; }
        public int? TotalDeCajas { get; set; }
    }
}
