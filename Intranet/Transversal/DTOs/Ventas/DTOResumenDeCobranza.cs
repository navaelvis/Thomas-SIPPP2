using System;
using System.Runtime.CompilerServices;

namespace Transversal.DTOs.Ventas
{
    public class DTOResumenDeCobranza
    {
        public decimal Cobrado
        {
            get;
            set;
        }

        public decimal? Cumplimiento
        {
            get;
            set;
        }

        public decimal Cuota
        {
            get;
            set;
        }

        public decimal? DiasCalle
        {
            get;
            set;
        }

        public decimal? DiasCalleSinCadena
        {
            get;
            set;
        }

        public decimal? DiasCalleSoloCadena
        {
            get;
            set;
        }

        public string Ruta
        {
            get;
            set;
        }

        public DTOResumenDeCobranza()
        {
        }
    }
}