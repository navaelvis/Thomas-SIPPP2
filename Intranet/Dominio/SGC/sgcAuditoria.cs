using System;

namespace Dominio.SGC
{
    /// <summary>
    /// Descripción breve de sgcAuditoria
    /// </summary>
    public partial class sgcAuditoria
    {
        public sgcAuditoria()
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

        private int _idAuditorLider;
        public int IdAuditorLider
        {
            get { return _idAuditorLider; }
            set { _idAuditorLider = value; }
        }

        private string _auditorLider;
        public string AuditorLider
        {
            get { return _auditorLider; }
            set { _auditorLider = value; }
        }

        private int _idTipoAuditoria;
        public int IdTipoAuditoria
        {
            get { return _idTipoAuditoria; }
            set { _idTipoAuditoria = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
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