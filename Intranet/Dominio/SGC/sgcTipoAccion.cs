using System;

namespace Dominio.SGC
{
    /// <summary>
    /// Descripción breve de sgcTipoAccion
    /// </summary>
    public partial class sgcTipoAccion
    {
        public sgcTipoAccion()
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

        private string _codigoTipoAccion;
        public string CodigoTipoAccion
        {
            get { return _codigoTipoAccion; }
            set { _codigoTipoAccion = value; }
        }

        private bool _activo;
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private bool _calidad;
        public bool Calidad
        {
            get { return _calidad; }
            set { _calidad = value; }
        }

        private bool _sha;
        public bool SHA
        {
            get { return _sha; }
            set { _sha = value; }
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