using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Polipropileno2.Termoformado
{
    public partial class DTOProduccionDeIngenieroDeOperacionesDePP2
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int IdTurno { get; set; }
        public string CodigoDeTunro { get; set; }
        public int IdMaquina { get; set; }
        public string NombreDeMaquina { get; set; }
        public int IdOperador { get; set; }
        public string NombreDeOperador { get; set; }
        public int IdSupervisor { get; set; }
        public string NombreDeSupervisor { get; set; }
        public int IdProducto { get; set; }
        public string CodigoDeProducto { get; set; }
        public int CantidadDeCajas { get; set; }
    }
}