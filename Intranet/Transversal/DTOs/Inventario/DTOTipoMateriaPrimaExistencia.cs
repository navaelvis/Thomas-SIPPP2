using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Transversal.DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOTipoMateriaPrimaExistencia
    /// </summary>
    public partial class DTOTipoMateriaPrimaExistencia
    {
        public int IdTipoMateriaPrima { get; set; }
        public string CodigoTipoMateriaPrima { get; set; }
        public decimal Existencia { get; set; }
    }
}