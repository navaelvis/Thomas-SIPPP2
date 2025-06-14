using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Operaciones.Poliestireno.Laminacion
{
    public partial class DTOParametroDeLaminadora
    {
        public int Id { get; set; }
        public int NumeroDeBobina { get; set; }
        public string CodigoDeProducto { get; set; }
        public decimal VelocidadDePulido { get; set; }
        public decimal VelocidadDeGoma { get; set; }
        public decimal VelocidadDeBomba { get; set; }
        public decimal PresionDeBomba { get; set; }
        public decimal PotenciaDeMotor { get; set; }
    }
}
