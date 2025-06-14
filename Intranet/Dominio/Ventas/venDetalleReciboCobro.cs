using System;

namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de Cobro
    /// </summary>
    public partial class venDetalleReciboCobro
    {
        public venDetalleReciboCobro()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _numeAfec;
        public string NumeAfec
        {
            get { return _numeAfec; }
            set { _numeAfec = value; }
        }

        private string _codiClie;
        public string CodiClie
        {
            get { return _codiClie; }
            set { _codiClie = value; }
        }

        private string _codiRuta;
        public string CodiRuta
        {
            get { return _codiRuta; }
            set { _codiRuta = value; }
        }

        private string _tipoCobr;
        public string TipoCobr
        {
            get { return _tipoCobr; }
            set { _tipoCobr = value; }
        }

        private string _tipoAfec;
        public string TipoAfec
        {
            get { return _tipoAfec; }
            set { _tipoAfec = value; }
        }

        private DateTime? _fCheque;
        public DateTime? FCheque
        {
            get { return _fCheque; }
            set { _fCheque = value; }
        }
        
        #endregion
    }
}