using System;
using System.Collections.Generic;
using Transversal.DTOs.Inventario;

namespace Modelo.Compras.OrdenDeCompra
{
    public partial class comOrdenDeCompraViewModel
    {
        public string NumeroDeOrdenDeCompra { get; set; }
        public string NumeroDeCotizacion { get; set; }
        public decimal? TasaDeCambio { get; set; }
        public int IdProveedor { get; set; }
        public int IdGrupoDeproveedor { get; set; }
        public List<DTOArticuloParaOrdenDeCompra> Articulos { get; set; }
        public decimal AlicuotaDeIVA { get; set; }
        public List<Tuple<string, string>> Solicitantes { get; set; }
        public string Observacion { get; set; }
        public string Solicitante { get; set; }
        public bool Completa { get; set; }
        public string Usuario { get; set; }
        public string Info { get; set; }
    }
}
