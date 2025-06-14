using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Transversal.DTOs.Ventas
{
    public class DTOEstadoDeCobranza
    {
        public int Ano
        {
            get;
            set;
        }

        public List<DTODetalleDeCobranza> Detalle { get; set; } = new List<DTODetalleDeCobranza>();

        public bool EsMovil
        {
            get;
            set;
        }

        public string Mes
        {
            get;
            set;
        }

        public List<DTOResumenDeCobranza> Resumen { get; set; } = new List<DTOResumenDeCobranza>();

        public List<string> Rutas
        {
            get;
            set;
        }

        public DTOEstadoDeCobranza()
        {
        }
    }
}