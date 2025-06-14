using System;

namespace Dominio.SGC
{
    /// <summary>
    /// Descripción breve de sgcTipoProductoNoConforme
    /// </summary>
    public partial class sgcTipoProductoNoConforme
    {
        public sgcTipoProductoNoConforme()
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

        private string _codigoTipoProductoNoConforme;
        public string CodigoTipoProductoNoConforme
        {
            get { return _codigoTipoProductoNoConforme; }
            set { _codigoTipoProductoNoConforme = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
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