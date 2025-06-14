using System;
using System.Collections.Generic;

namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de Factura
    /// </summary>
    public partial class venFactura
    {
        public venFactura()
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

        private string _nula;
        public string Nula
        {
            get { return _nula; }
            set { _nula = value; }
        }

        private string _numeFact;
        public string NumeFact
        {
            get { return _numeFact; }
            set { _numeFact = value; }
        }

        private venRuta _ruta;
        public venRuta Ruta
        {
            get { return _ruta; }
            set { _ruta = value; }
        }

        private List<venFacturaDetalle> _detalles;
        public List<venFacturaDetalle> Detalles
        {
            get { return _detalles; }
            set { _detalles = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private string _numeGuia;
        public string NumeGuia
        {
            get { return _numeGuia; }
            set { _numeGuia = value; }
        }

        #endregion
    }
}