using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Compras
{
    public partial class DTOOrdenDeCompraDetalle
    {
        public int Id { get; set; }
        public int NumeroDeItem { get; set; }
        public int IdArticulo { get; set; }
        public string Articulo { get; set; }
        public decimal Cantidad { get; set; }
        public double Precio { get; set; }
        public bool Excento { get; set; }
    }
}
