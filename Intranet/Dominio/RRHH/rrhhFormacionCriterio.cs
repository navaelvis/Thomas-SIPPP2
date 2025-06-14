using System;

namespace Dominio.RRHH
{
    public partial class rrhhFormacionCriterio
    {
        public rrhhFormacionCriterio()
        {
        }

        #region
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigoDeCriterio;
        public string CodigoDeCriterio
        {
            get { return _codigoDeCriterio; }
            set { _codigoDeCriterio = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private bool _participanteSupervisor;
        public bool ParticipanteSupervisor
        {
            get { return _participanteSupervisor; }
            set { _participanteSupervisor = value; }
        }
        private bool _activo;
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; }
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
