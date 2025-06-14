using System;

namespace Dominio.Compras
{
    public partial class comRequisicionDeCompra
    {
        public comRequisicionDeCompra()
        { }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private int _idProceso;
        public int IdProceso
        {
            get { return _idProceso; }
            set { _idProceso = value; }
        }

        private int _idPrioridad;
        public int IdPrioridad
        {
            get { return _idPrioridad; }
            set { _idPrioridad = value; }
        }

        private string _solicitante;
        public string Solicitante
        {
            get { return _solicitante; }
            set { _solicitante = value; }
        }

        private string _uso;
        public string Uso
        {
            get { return _uso; }
            set { _uso = value; }
        }

        private bool _aprovado;
        public bool Aprobado
        {
            get { return _aprovado; }
            set { _aprovado = value; }
        }

        private bool _cancelado;
        public bool Cancelado
        {
            get { return _cancelado; }
            set { _cancelado = value; }
        }

        private bool _completa;
        public bool Completa
        {
            get { return _completa; }
            set { _completa = value; }
        }

        private int _correlativo;
        public int Correlativo
        {
            get { return _correlativo; }
            set { _correlativo = value; }
        }

        private string _codigoRequisicionDeCompra;
        public string CodigoRequisicionDeCompra
        {
            get { return _codigoRequisicionDeCompra; }
            set { _codigoRequisicionDeCompra = value; }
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
