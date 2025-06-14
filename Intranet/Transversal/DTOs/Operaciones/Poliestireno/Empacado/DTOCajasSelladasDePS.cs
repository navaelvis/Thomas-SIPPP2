using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Poliestireno.Empacado
{
    public partial class DTOCajasSelladasDePS
    {
        public int IdDeCajasSelladas { get; set; }
        public string CodigoDeMaquina { get; set; }
        public string CodigoDeProducto { get; set; }
        public decimal? Peso1 { get; set; }
        public decimal? Peso2 { get; set; }
        public decimal? Peso3 { get; set; }
        public decimal? Peso4 { get; set; }
        public decimal? Peso5 { get; set; }
        public decimal? Peso6 { get; set; }
        public decimal? Peso7 { get; set; }
        public decimal? Peso8 { get; set; }
        public decimal? Peso9 { get; set; }
        public decimal? Peso10 { get; set; }
        public int? TotalCajas { get; set; }
    }
}
