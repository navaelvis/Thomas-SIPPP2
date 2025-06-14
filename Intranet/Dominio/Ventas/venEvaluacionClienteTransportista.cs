using System;

namespace Dominio.Ventas
{
    public partial class venEvaluacionClienteTransportista
    {
        public venEvaluacionClienteTransportista()
        {
        }

        #region
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _guia;
        public string Guia
        {
            get { return _guia; }
            set { _guia = value; }
        }

        private DateTime _fechaDeGuia;
        public DateTime FechaDeGuia
        {
            get { return _fechaDeGuia; }
            set { _fechaDeGuia = value; }
        }

        private string _chofer;
        public string Chofer
        {
            get { return _chofer; }
            set { _chofer = value; }
        }

        private string _factura;
        public string Factura
        {
            get { return _factura; }
            set { _factura = value; }
        }

        private int _idAspecto;
        public int IdAspecto
        {
            get { return _idAspecto; }
            set { _idAspecto = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private int _calificacion;
        public int Calificacion
        {
            get { return _calificacion; }
            set { _calificacion = value; }
        }

        private DateTime? _fechaCreacion;
        public DateTime? FechaCreacion
        {
            get { return _fechaCreacion; }
            set { _fechaCreacion = value; }
        }

        private DateTime? _fechaModificacion;
        public DateTime? FechaModificacion
        {
            get { return _fechaModificacion; }
            set { _fechaModificacion = value; }
        }

        private string _usuario;
        public string Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
        }
        #endregion
    }
}
