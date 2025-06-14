using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Transversal.DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOMateriaPrimaRequisicionDetalle
    /// </summary>
    public partial class DTOMateriaPrimaRequisicionDetalle
    {
        public int Id { get; set; }
        public int IdTipoMateriaPrima { get; set; }
        public string DescripcionTipoMateriaPrima { get; set; }
        public decimal Estibas { get; set; }
        public decimal Cubigbag { get; set; }
        public decimal Sacos { get; set; }
        public decimal Cantidad { get; set; }
        public int idMovimientoMateriaPrima { get; set; }
        public string NumeroDeLote { get; set; }
    }
}