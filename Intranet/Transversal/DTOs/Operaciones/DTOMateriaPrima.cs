using System;

namespace Transversal.DTOs.Operaciones
{
    public partial class DTOMateriaPrima
    {
        public string Lote { get; set; }
        public string Referencia { get; set; }
        public DateTime? FechaDeCompra { get; set; }
        public DateTime? FechaDeRecepcion { get; set; }
    }
}