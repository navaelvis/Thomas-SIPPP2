using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Transversal.DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOArticuloCantidad
    /// </summary>
    public partial class DTOArticuloCantidad
    {
        public int IdArticulo { get; set; }
        public decimal Cantidad { get; set; }
        public string NumeroDeLote { get; set; }
    }
}