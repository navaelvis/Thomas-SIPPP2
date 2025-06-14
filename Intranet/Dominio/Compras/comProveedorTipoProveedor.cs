using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comProveedorTipoProveedor
    /// </summary>
    public partial class comProveedorTipoProveedor
    {
        public comProveedorTipoProveedor()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idProveedor;
        public int IdProveedor
        {
            get { return _idProveedor; }
            set { _idProveedor = value; }
        }

        private int _idGrupoProveedor;
        public int IdGrupoProveedor
        {
            get { return _idGrupoProveedor; }
            set { _idGrupoProveedor = value; }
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