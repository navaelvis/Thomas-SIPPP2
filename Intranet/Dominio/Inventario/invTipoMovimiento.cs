using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invTipoMovimiento
    /// </summary>
    public partial class invTipoMovimiento
    {
        public invTipoMovimiento()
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

        private string _codigoTipoMovimiento;
        public string CodigoTipoMovimiento
        {
            get { return _codigoTipoMovimiento; }
            set { _codigoTipoMovimiento = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private bool _entradaSalida;
        public bool EntradaSalida
        {
            get { return _entradaSalida; }
            set { _entradaSalida = value; }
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