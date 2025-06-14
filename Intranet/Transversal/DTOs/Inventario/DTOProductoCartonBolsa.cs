using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Transversal.DTOs.Inventario
{
    /// <summary>
    /// Descripción breve de DTOProductoCartonBolsa
    /// </summary>
    public partial class DTOProductoCartonBolsa
    {
        public int IdProducto { get; set; }
        public int IdCarton { get; set; }
        public int IdBolsa { get; set; }
        public decimal Cajas { get; set; }
        public decimal Bolsas { get; set; }
        public string LoteCajas { get; set; }
        public string LoteBolsas { get; set; }
        public int idMovimientoCarton { get; set; }
        public int idMovimientoBolsa { get; set; }
        public string Ubicacion { get; set; }
    }
}