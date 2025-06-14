using System;

namespace Dominio.RRHH
{
    public partial class rrhhFormacion
    {
        public rrhhFormacion()
        {
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        
        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private int _idEstado;
        public int IdEstado
        {
            get { return _idEstado; }
            set { _idEstado = value; }
        }

        //private bool _ejecutada;
        //public bool Ejecutada
        //{
        //    get { return _ejecutada; }
        //    set { _ejecutada = value; }
        //}

        //private bool _activa;
        //public bool Activa
        //{
        //    get { return _activa; }
        //    set { _activa = value; }
        //}

        private DateTime _fechaInicio;
        public DateTime FechaInicio
        {
            get { return _fechaInicio; }
            set { _fechaInicio = value; }
        }

        private DateTime _fechaFin;
        public DateTime FechaFin
        {
            get { return _fechaFin; }
            set { _fechaFin = value; }
        }

        private int? _idTutor;
        public int? IdTutor
        {
            get { return _idTutor; }
            set { _idTutor = value; }
        }

        private string _tutor;
        public string Tutor
        {
            get { return _tutor; }
            set { _tutor = value; }
        }

        private int? _idEmpresa;
        public int? IdEmpresa
        {
            get { return _idEmpresa; }
            set { _idEmpresa = value; }
        }

        private string _empresa;
        public string Empresa
        {
            get { return _empresa; }
            set { _empresa = value; }
        }

        private string _lugar;
        public string Lugar
        {
            get { return _lugar; }
            set { _lugar = value; }
        }

        private string _duracion;
        public string Duracion
        {
            get { return _duracion; }
            set { _duracion = value; }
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
