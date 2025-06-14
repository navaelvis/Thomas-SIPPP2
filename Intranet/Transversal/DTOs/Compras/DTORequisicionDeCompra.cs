using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Transversal.DTOs.Compras
{
    public partial class DTORequisicionDeCompra
    {
        public int Id { get; set; }
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }
        public string Solicitante { get; set; }
        public string Prioridad { get; set; }
        public string Proceso { get; set; }
        public string Uso { get; set; }
        public IEnumerable<DTOArticuloParaRequisicion> Articulos { get; set; }
        public bool Completa { get; set; }
    }
}
