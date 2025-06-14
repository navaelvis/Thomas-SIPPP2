using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.DTOs.Inventario;

namespace Transversal.DTOs.Compras
{
    public partial class DTOOrdenDeCompra
    {
        public int Id { get; set; }
        public string NumeroDeOrdenDeCompra { get; set; }
        public string NumeroDeCotizacion { get; set; }
        public decimal? TasaDeCambio { get; set; }
        public int IdProveedor { get; set; }
        public string Proveedor { get; set; }
        public string Rif { get; set; }
        public string Direccion { get; set; }
        public string PersonaDeContacto { get; set; }
        public string Telefono { get; set; }
        public int IdGrupoDeProveedor { get; set; }
        public string GrupoDeProveedor { get; set; }
        public List<DTOArticuloParaOrdenDeCompra> Articulos { get; set; } = new List<DTOArticuloParaOrdenDeCompra>();
        public decimal AlicuotaDeIVA { get; set; }
        public List<Tuple<string, string>> Solicitantes { get; set; }
        public string Observacion { get; set; }
        public string Solicitante { get; set; }
        public bool Completa { get; set; }
        public string Usuario { get; set; }
    }
}
