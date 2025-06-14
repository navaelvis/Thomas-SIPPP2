using System;

namespace Dominio.SGC
{
    /// <summary>
    /// Descripción breve de sgcSeguimientoAccion
    /// </summary>
    public partial class sgcSeguimientoAccion
    {
        public sgcSeguimientoAccion()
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

        private int _idAccion;
        public int IdAccion
        {
            get { return _idAccion; }
            set { _idAccion = value; }
        }

        private string _comentario;
        public string Comentario
        {
            get { return _comentario; }
            set { _comentario = value; }
        }

        private int _porcentajeDeAvance;
        public int PorcentajeDeAvance
        {
            get { return _porcentajeDeAvance; }
            set { _porcentajeDeAvance = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private DateTime? _extensionDeFechaFin;
        public DateTime? ExtensionDeFechaFin
        {
            get { return _extensionDeFechaFin; }
            set { _extensionDeFechaFin = value; }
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