using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Transversal.DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOArticuloExistencia
    /// </summary>
    public partial class DTOArticuloExistencia
    {
        public int IdArticulo { get; set; }
        public string CodigoArticulo { get; set; }
        public string Descripcion { get; set; }
        public decimal Existencia { get; set; }
    }
}