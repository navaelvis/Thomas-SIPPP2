using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Transversal.DTOs.Compras
{
    /// <summary>
    /// Descripción breve de DTOOrdenDeCompraParaAprobar
    /// </summary>
    public partial class DTOOrdenDeCompraParaAprobar
    {
        public int Id { get; set; }
        public string NumeroDeOC { get; set; }
        public string NumeroDeCotizacion { get; set; }
        public DateTime Fecha { get; set; }
        public string Proveedor { get; set; }
        public double Total { get; set; }
        public string Observacion { get; set; }
        public string Solicitante { get; set; }
        public List<DTOOrdenDeCompraDetalle> Articulos { get; set; }
        public DTOOrdenDeCompraParaAprobar()
        {
            Articulos = new List<DTOOrdenDeCompraDetalle>();
        }
        public bool Aprobada { get; set; }
    }
}