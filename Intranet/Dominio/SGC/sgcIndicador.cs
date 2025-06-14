using System;

namespace Dominio.SGC
{
    public partial class sgcIndicador
    {
        public sgcIndicador()
        {

        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigoDeIndicacdor;
        public string CodigoDeIndicador
        {
            get { return _codigoDeIndicacdor; }
            set { _codigoDeIndicacdor = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private int _idProceso;
        public int IdProceso
        {
            get { return _idProceso; }
            set { _idProceso = value; }
        }

        private string _nombreDeIndicador;
        public string NombreDeIndicador
        {
            get { return _nombreDeIndicador; }
            set { _nombreDeIndicador = value; }
        }

        //private int? _idObjetivoEstrategico;
        //public int? IdObjetivoEstrategico
        //{
        //    get { return _idObjetivoEstrategico; }
        //    set { _idObjetivoEstrategico = value; }
        //}

        //private int? _idObjetivoDeCalidad;
        //public int? IdObjetivoDeCalidad
        //{
        //    get { return _idObjetivoDeCalidad; }
        //    set { _idObjetivoDeCalidad = value; }
        //}

        private string _fuentesDeInformacion;
        public string FuentesDeInformacion
        {
            get { return _fuentesDeInformacion; }
            set { _fuentesDeInformacion = value; }
        }

        private string _unidadDeMedida;
        public string UnidadDeMedida
        {
            get { return _unidadDeMedida; }
            set { _unidadDeMedida = value; }
        }

        private string _registroControlDeInformacion;
        public string RegistroControlDeInformacion
        {
            get { return _registroControlDeInformacion; }
            set { _registroControlDeInformacion = value; }
        }

        private string _responsable;
        public string Responsable
        {
            get { return _responsable; }
            set { _responsable = value; }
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

        private bool _activo;
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; }
        }

        #endregion
    }
}
