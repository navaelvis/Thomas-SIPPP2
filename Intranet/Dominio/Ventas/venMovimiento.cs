using System;

namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de Movimiento
    /// </summary>
    public partial class venMovimiento
    {
        public venMovimiento()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _codiProd;
        public string CodiProd
        {
            get { return _codiProd; }
            set { _codiProd = value; }
        }

        private string _tipoMovi;
        public string TipoMovi
        {
            get { return _tipoMovi; }
            set { _tipoMovi = value; }
        }

        private decimal _cantidad;
        public decimal Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }

        private DateTime _fechaMovimiento;
        public DateTime FechaMovimiento
        {
            get { return _fechaMovimiento; }
            set { _fechaMovimiento = value; }
        }

        #endregion
    }
}