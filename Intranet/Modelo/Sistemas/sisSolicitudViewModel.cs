using Dominio.RRHH;
using Dominio.Sistemas;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Modelo.Sistemas
{
    public partial class sisSolicitudViewModel
    {
        public List<sisSolicitud> Solicitudes { get; set; } = new List<sisSolicitud>();
        public List<rrhhTrabajador> Trabajadores { get; set; } = new List<rrhhTrabajador>();
        public int Id { get; set; }
        public int IdTrabajador { get; set; }
        public string Solicitante { get; set; }
        [DataType(DataType.Date)]
        public DateTime FechaDeSolicitud { get; set; }
        public string Referencia { get; set; }
        public string Descripcion { get; set; }
        public string Observacion { get; set; }
        public string Estado { get; set; }
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }
        [DataType(DataType.Date)]
        public DateTime FechaFin { get; set; }
        public string Info { get; set; } = "";
        public bool Admin { get; set; }
    }
}