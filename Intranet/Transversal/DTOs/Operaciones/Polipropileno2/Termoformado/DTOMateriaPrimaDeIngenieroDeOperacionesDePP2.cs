using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno2.Termoformado
{
    public partial class DTOMateriaPrimaDeIngenieroDeOperacionesDePP2
    {
        public int Id { get; set; }
        public int IdTipoDeMateriaPrima { get; set; }
        public string CodigoDeMateriaPrima { get; set; }
        public int IdLote { get; set; }
        public string NumeroDeLote { get; set; }
        //public DateTime Fecha { get; set; }
        //public int IdOperador { get; set; }
        //public int IdMaquina { get; set; }
        //public int IdTurno { get; set; }
        public decimal? NumeroDeEstibas { get; set; }
        public decimal? Cubigbag { get; set; }
        public decimal? Sacos { get; set; }
        public decimal Cantidad { get; set; }
    }
}