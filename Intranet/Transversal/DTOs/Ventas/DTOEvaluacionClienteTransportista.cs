using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transversal.DTOs.Ventas
{
    public partial class DTOEvaluacionClienteTransportista
    {
        public int Id { get; set; }
        public string Guia { get; set; }
        public string Factura { get; set; }
        public int IdAspecto { get; set; }
        public int Calificacion { get; set; }
    }
}
