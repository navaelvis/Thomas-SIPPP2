using Dominio.Compras;
using System.Collections.Generic;
using Transversal.DTOs.Compras;

namespace Modelo.Compras.OrdenDeCompra
{
    public partial class comAprobarViewModel
    {
        public List<DTOOrdenDeCompraParaAprobar> OrdenesPorAprobar { get; set; }
        public string NumeroDeOrden { get; set; }
        public string Proveedor { get; set; }
        public List<comOrdenCompraDetalle> Articulos { get; set; }
        public string Observacion { get; set; }
        public string Solicitante { get; set; }
    }
}
