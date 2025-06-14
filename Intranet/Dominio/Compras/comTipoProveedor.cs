using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comTipoProveedor
    /// </summary>
    public partial class comTipoProveedor
    {
        public comTipoProveedor()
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

        private string _codigoTipoProveedor;
        public string CodigoTipoProveedor
        {
            get { return _codigoTipoProveedor; }
            set { _codigoTipoProveedor = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private int? _idGrupoProveedor;
        public int? IdGrupoProveedor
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