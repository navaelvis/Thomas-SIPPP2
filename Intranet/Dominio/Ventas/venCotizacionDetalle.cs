using System;

namespace Dominio.Ventas
{
    public partial class venCotizacionDetalle
    {
        public venCotizacionDetalle()
        {

        }

        #region Campos
        private int _numePedi;
        public int NumePedi
        {
            get { return _numePedi; }
            set { _numePedi = value; }
        }

        private string _codiProd;
        public string CodiProd
        {
            get { return _codiProd; }
            set { _codiProd = value; }
        }

        private string _codiClie;
        public string CodiClie
        {
            get { return _codiClie; }
            set { _codiClie = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private int _cajas;
        public int Cajas
        {
            get { return _cajas; }
            set { _cajas = value; }
        }

        #endregion
    }
}
