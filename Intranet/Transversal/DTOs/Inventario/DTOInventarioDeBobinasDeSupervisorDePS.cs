using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Transversal.DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOInventarioDeBobinasDeSupervisorDePS
    /// </summary>
    public partial class DTOInventarioDeBobinasDeSupervisorDePS
    {
        public int IdProducto { get; set; }
        public string CodigoDeProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PesoTotal { get; set; }
    }
}