using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comArticuloProveedor
    /// </summary>
    public partial class comArticuloProveedor
    {
        public comArticuloProveedor()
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

        private int _idArticulo;
        public int IdArticulo
        {
            get { return _idArticulo; }
            set { _idArticulo = value; }
        }

        private string _codigoProveedor;
        public string CodigoProveedor
        {
            get { return _codigoProveedor; }
            set { _codigoProveedor = value; }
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