using System;
using System.Runtime.CompilerServices;

namespace Transversal.DTOs.Ventas
{
    public class DTODetalleDeCobranza
    {
        public string Cliente
        {
            get;
            set;
        }

        public decimal Cobrado
        {
            get;
            set;
        }

        public string CodigoDeCliente
        {
            get;
            set;
        }

        public string ColorDeFondo
        {
            get;
            set;
        }

        public string ColorDeLetra
        {
            get;
            set;
        }

        public int? DiasCalle
        {
            get;
            set;
        }

        public int? DiasCalleSinCadena
        {
            get;
            set;
        }

        public int? DiasCalleSoloCadena
        {
            get;
            set;
        }

        public string Factura
        {
            get;
            set;
        }

        public DateTime Fecha
        {
            get;
            set;
        }

        public string FechaDePago
        {
            get;
            set;
        }

        public string FechaDeRecepcion
        {
            get;
            set;
        }

        public string Ruta
        {
            get;
            set;
        }

        public decimal Total
        {
            get;
            set;
        }

        public DTODetalleDeCobranza()
        {
        }
    }
}