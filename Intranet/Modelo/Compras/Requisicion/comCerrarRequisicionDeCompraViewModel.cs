using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Transversal.DTOs.Compras;

namespace Modelo.Compras.Requisicion
{
    public class comCerrarRequisicionDeCompraViewModel
    {
        public int? Id { get; set; }
        [DataType(DataType.Date)]
        public DateTime? Fecha { get; set; }
        public string Solicitante { get; set; }
        public List<DTORequisicionDeCompra> RequisicionesEnProceso { get; set; }
    }
}
