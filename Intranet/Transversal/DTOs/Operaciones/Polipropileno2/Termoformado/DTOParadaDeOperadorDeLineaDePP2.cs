using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno2.Termoformado
{
    public partial class DTOParadaDeOperadorDeLineaDePP2
    {
        public int Id { get; set; }
        public string HoraDeParada { get; set; }
        public decimal TiempoDeParada { get; set; }
        public int IdGrupoDeCausaDeParada { get; set; }
        public string CodigoDeGrupoDeCausaDeParada { get; set; }
        public int IdCausaDeParada { get; set; }
        public string CodigoDeCausaDeParada { get; set; }
        public int IdOperador { get; set; }
        public int IdMaquina { get; set; }
        public int IdTurno { get; set; }
        public DateTime Fecha { get; set; }
    }
}