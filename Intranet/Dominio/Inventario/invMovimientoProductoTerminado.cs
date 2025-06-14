using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invAlmacen
    /// </summary>
    public partial class invMovimientoProductoTerminado
    {
        public invMovimientoProductoTerminado()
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

        private int _idAlmacen;
        public int IdAlmacen
        {
            get { return _idAlmacen; }
            set { _idAlmacen = value; }
        }

        private int _idPasillo;
        public int IdPasillo
        {
            get { return _idPasillo; }
            set { _idPasillo = value; }
        }

        private int _idNivel;
        public int IdNivel
        {
            get { return _idNivel; }
            set { _idNivel = value; }
        }

        private int _idPosicion;
        public int IdPosicion
        {
            get { return _idPosicion; }
            set { _idPosicion = value; }
        }

        private string _ubicacion;
        public string Ubicacion
        {
            get { return _ubicacion; }
            set { _ubicacion = value; }
        }

        private int _idProducto;
        public int IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private int _idEstibado;
        public int IdEstibado
        {
            get { return _idEstibado; }
            set { _idEstibado = value; }
        }

        private int _idTipoDeMovimiento;
        public int IdTipoDeMovimiento
        {
            get { return _idTipoDeMovimiento; }
            set { _idTipoDeMovimiento = value; }
        }

        private bool _completa;
        public bool Completa
        {
            get { return _completa; }
            set { _completa = value; }
        }

        private int _cantidad;
        public int Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }

        private string _numeroDeLote;
        public string NumeroDeLote
        {
            get { return _numeroDeLote; }
            set { _numeroDeLote = value; }
        }

        private string _codigoMovimiento;
        public string CodigoMovimiento
        {
            get { return _codigoMovimiento; }
            set { _codigoMovimiento = value; }
        }

        private bool _aprobado;
        public bool Aprobado
        {
            get { return _aprobado; }
            set { _aprobado = value; }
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