using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invMovimiento
    /// </summary>
    public partial class invMovimiento
    {
        public invMovimiento()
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

        private int _idArticulo;
        public int IdArticulo
        {
            get { return _idArticulo; }
            set { _idArticulo = value; }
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

        private string _ubicacion;
        public string Ubicacion
        {
            get { return _ubicacion; }
            set { _ubicacion = value; }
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

        private string _codigoMovimiento;
        public string CodigoMovimiento
        {
            get { return _codigoMovimiento; }
            set { _codigoMovimiento = value; }
        }

        #endregion
    }
}