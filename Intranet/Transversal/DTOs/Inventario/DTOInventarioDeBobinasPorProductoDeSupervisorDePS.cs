using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Transversal.DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOInventarioDeBobinasPorProductoDeSupervisorDePS
    /// </summary>
    public partial class DTOInventarioDeBobinasPorProductoDeSupervisorDePS
    {
        public int IdProducto { get; set; }
        public string CodigoDeProducto { get; set; }
        public string FechaDeBobina { get; set; }
        public int? NumeroDeBobina { get; set; }
        public decimal Peso { get; set; }
    }
}