using System;

namespace Dominio.SHA
{
    /// <summary>
    /// Descripción breve de shaAddionSHA
    /// </summary>
    public partial class shaAccionSHA
    {
        public shaAccionSHA()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigoAccion;
        public string CodigoAccion
        {
            get { return _codigoAccion; }
            set { _codigoAccion = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private int _idTipoAccion;
        public int IdTipoAccion
        {
            get { return _idTipoAccion; }
            set { _idTipoAccion = value; }
        }

        private int _idEstadoAccion;
        public int IdEstadoAccion
        {
            get { return _idEstadoAccion; }
            set { _idEstadoAccion = value; }
        }

        private int _idViaDeteccion;
        public int IdViaDeteccion
        {
            get { return _idViaDeteccion; }
            set { _idViaDeteccion = value; }
        }

        private int _idProceso;
        public int IdProceso
        {
            get { return _idProceso; }
            set { _idProceso = value; }
        }

        private string _personaQueDetecta;
        public string PersonaQueDetecta
        {
            get { return _personaQueDetecta; }
            set { _personaQueDetecta = value; }
        }

        private int? _idAreaQueImpacta;
        public int? IdAreaQueImpacta
        {
            get { return _idAreaQueImpacta; }
            set { _idAreaQueImpacta = value; }
        }
        
        private int _correlativo;
        public int Correlativo
        {
            get { return _correlativo; }
            set { _correlativo = value; }
        }

        private string _numeroReporte;
        public string NumeroReporte
        {
            get { return _numeroReporte; }
            set { _numeroReporte = value; }
        }

        private string _referencia;
        public string Referencia
        {
            get { return _referencia; }
            set { _referencia = value; }
        }

        private string _lugarEspecifico;
        public string LugarEspecifico
        {
            get { return _lugarEspecifico; }
            set { _lugarEspecifico = value; }
        }

        private string _situacionDetectada;
        public string SituacionDetectada
        {
            get { return _situacionDetectada; }
            set { _situacionDetectada = value; }
        }

        private string _responsable;
        public string Responsable
        {
            get { return _responsable; }
            set { _responsable = value; }
        }

        private DateTime? _fechaEnDesarrollo;
        public DateTime? FechaEnDesarrollo
        {
            get { return _fechaEnDesarrollo; }
            set { _fechaEnDesarrollo = value; }
        }

        private DateTime? _fechaCierre;
        public DateTime? FechaCierre
        {
            get { return _fechaCierre; }
            set { _fechaCierre = value; }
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