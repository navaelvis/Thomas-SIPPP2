using Datos;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Transversal.Enums;

namespace Aplicacion.RRHH
{
    /// <summary>
    /// Descripción breve de ServicioEvaluacion
    /// </summary>
    public partial class ServicioRRHHEvaluacion
    {
        public static decimal CalcularEvaluacion(List<rrhhEvaluacionDetalle> pEvaluacionDetalle)
        {
            return Math.Round((decimal)pEvaluacionDetalle.Sum(eva => eva.Calificacion) / (decimal)pEvaluacionDetalle.Count(), 2);
        }
    }
}