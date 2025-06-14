using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invAjusteMateriaPrima
    /// </summary>
    public partial class invAjusteMateriaPrima
    {
        public invAjusteMateriaPrima()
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

        private string _codigoAjusteMateriaPrima;
        public string CodigoAjusteMateriaPrima
        {
            get { return _codigoAjusteMateriaPrima; }
            set { _codigoAjusteMateriaPrima = value; }
        }

        #endregion
    }
}