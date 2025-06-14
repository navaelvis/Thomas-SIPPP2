using System;
using System.Collections.Generic;

namespace Transversal.DTOs.Compras
{
    public partial class DTOProveedorParaOrdenDeCompra
    {
        public int IdProveedor { get; set; }
        public string Rif { get; set; }
        public string NombreDeProveedor { get; set; }
        public string RazonSocial { get; set; }
        public string Direccion { get; set; }
        public string Telefonos { get; set; }
        public string PersonaDeContacto { get; set; }
        public List<Tuple<int, string>> GrupoDeProveedor { get; set; }
    }
}
