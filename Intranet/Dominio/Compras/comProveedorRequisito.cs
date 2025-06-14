using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comProveedorRequisito
    /// </summary>
    public partial class comProveedorRequisito
    {
        public comProveedorRequisito()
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

        private int _idRequisito;
        public int IdRequisito
        {
            get { return _idRequisito; }
            set { _idRequisito = value; }
        }

        private bool _entregado;
        public bool Entregado
        {
            get { return _entregado; }
            set { _entregado = value; }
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