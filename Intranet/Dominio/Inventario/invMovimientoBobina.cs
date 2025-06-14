using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invMovimientoBobina
    /// </summary>
    public partial class invMovimientoBobina
    {
        public invMovimientoBobina()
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

        private int _idAlmacen;
        public int IdAlmacen
        {
            get { return _idAlmacen; }
            set { _idAlmacen = value; }
        }

        private int _idProducto;
        public int IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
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

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private string _usuarioQueAprueba;
        public string UsuarioQueAprueba
        {
            get { return _usuarioQueAprueba; }
            set { _usuarioQueAprueba = value; }
        }

        private string _codigoDeBobina;
        public string CodigoDeBobina
        {
            get { return _codigoDeBobina; }
            set { _codigoDeBobina = value; }
        }

        private int? _idTurno;
        public int? IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
        }

        private int? _idPlanta;
        public int? IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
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