using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Transversal.DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOTrasladoMateriaPrimaDetalle
    /// </summary>
    public partial class DTOTrasladoMateriaPrimaDetalle
    {
        public int IdAlmacenOrigen { get; set; }
        public int IdAlmacenDestino { get; set; }
        public int IdTipoMateriaPrima { get; set; }
        public int IdMovimientoMateriaPrima { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Estibas { get; set; }
        public decimal Sacos { get; set; }
        public decimal Cubigbag { get; set; }
        public string NumeroLote { get; set; }
        public double CostoUnitario { get; set; }
    }
}