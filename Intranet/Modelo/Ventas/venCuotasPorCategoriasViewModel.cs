using System.Collections.Generic;
using Transversal.DTOs.Ventas;

namespace Modelo.Ventas
{
    public partial class venCuotasPorCategoriasViewModel
    {
        public int Ano { get; set; }
        public string Mes { get; set; }
        public List<string> Rutas { get; set; } = new List<string>();
        public DTOCajasPorCategoria Facturas { get; set; }
    }
}
