using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invMovimientoMateriaPrima
    /// </summary>
    public partial class invMovimientoMateriaPrima
    {
        public invMovimientoMateriaPrima()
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

        private int _idTipoMovimiento;
        public int IdTipoMovimiento
        {
            get { return _idTipoMovimiento; }
            set { _idTipoMovimiento = value; }
        }

        private int _idTipoMateriaPrima;
        public int IdTipoMateriaPrima
        {
            get { return _idTipoMateriaPrima; }
            set { _idTipoMateriaPrima = value; }
        }

        private int _idAlmacen;
        public int IdAlmacen
        {
            get { return _idAlmacen; }
            set { _idAlmacen = value; }
        }

        private int? _idLote;
        public int? IdLote
        {
            get { return _idLote; }
            set { _idLote = value; }
        }

        private decimal _estibas;
        public decimal Estibas
        {
            get { return _estibas; }
            set { _estibas = value; }
        }

        private decimal _cubigbag;
        public decimal Cubigbag
        {
            get { return _cubigbag; }
            set { _cubigbag = value; }
        }

        private decimal _sacos;
        public decimal Sacos
        {
            get { return _sacos; }
            set { _sacos = value; }
        }

        private decimal _cantidad;
        public decimal Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }

        private bool _aprobado;
        public bool Aprobado
        {
            get { return _aprobado; }
            set { _aprobado = value; }
        }

        private double _costoUnitario;
        public double CostoUnitario
        {
            get { return _costoUnitario; }
            set { _costoUnitario = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private string _observacion;
        public string Observacion
        {
            get { return _observacion; }
            set { _observacion = value; }
        }

        private string _usuarioQueAprueba;
        public string UsuarioQueAprueba
        {
            get { return _usuarioQueAprueba; }
            set { _usuarioQueAprueba = value; }
        }

        private string _referencia;
        public string Referencia
        {
            get { return _referencia; }
            set { _referencia = value; }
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

        private string _codigoMovimientoMateriaPrima;
        public string CodigoMovimientoMateriaPrima
        {
            get { return _codigoMovimientoMateriaPrima; }
            set { _codigoMovimientoMateriaPrima = value; }
        }
        #endregion
    }
}