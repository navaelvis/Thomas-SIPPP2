using System;

namespace Dominio.SHA
{
    /// <summary>
    /// Descripción breve de shaPlanAccion
    /// </summary>
    public partial class shaPlanAccion
    {
        public shaPlanAccion()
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

        private int _numeroAccion;
        public int NumeroAccion
        {
            get { return _numeroAccion; }
            set { _numeroAccion = value; }
        }

        private string _accion;
        public string Accion
        {
            get { return _accion; }
            set { _accion = value; }
        }

        private string _responsable;
        public string Responsable
        {
            get { return _responsable; }
            set { _responsable = value; }
        }

        private DateTime _fechaInicio;
        public DateTime FechaInicio
        {
            get { return _fechaInicio; }
            set { _fechaInicio = value; }
        }

        private DateTime? _fechaFin;
        public DateTime? FechaFin
        {
            get { return _fechaFin; }
            set { _fechaFin = value; }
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