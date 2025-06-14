using System;

namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de Cobro
    /// </summary>
    public partial class venCobro
    {
        public venCobro()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _tipoDocu;
        public string TipoDocu
        {
            get { return _tipoDocu; }
            set { _tipoDocu = value; }
        }

        private string _numeDocu;
        public string NumeDocu
        {
            get { return _numeDocu; }
            set { _numeDocu = value; }
        }

        private decimal _monto;
        public decimal Monto
        {
            get { return _monto; }
            set { _monto = value; }
        }

        private decimal _abonos;
        public decimal Abonos
        {
            get { return _abonos; }
            set { _abonos = value; }
        }

        private string _tipoAfec;
        public string TipoAfec
        {
            get { return _tipoAfec; }
            set { _tipoAfec = value; }
        }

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

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private DateTime? _fCancel;
        public DateTime? FCancel
        {
            get { return _fCancel; }
            set { _fCancel = value; }
        }

        private DateTime _fechaCGS;
        public DateTime FechaCGS
        {
            get { return _fechaCGS; }
            set { _fechaCGS = value; }
        }
        
        #endregion
    }
}