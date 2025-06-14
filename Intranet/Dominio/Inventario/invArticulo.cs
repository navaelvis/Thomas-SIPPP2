using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invArticulo
    /// </summary>
    public partial class invArticulo
    {
        public invArticulo()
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

        private string _codigoArticulo;
        public string CodigoArticulo
        {
            get { return _codigoArticulo; }
            set { _codigoArticulo = value; }
        }

        private string _codigoProveedor;
        public string CodigoProveedor
        {
            get { return _codigoProveedor; }
            set { _codigoProveedor = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private bool _activo;
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; }
        }

        private decimal? _precioReferencia;
        public decimal? PrecioReferencia
        {
            get { return _precioReferencia; }
            set { _precioReferencia = value; }
        }

        private bool _excento;
        public bool Excento
        {
            get { return _excento; }
            set { _excento = value; }
        }

        private int? _idUnidadMedida;
        public int? IdUnidadMedida
        {
            get { return _idUnidadMedida; }
            set { _idUnidadMedida = value; }
        }

        private int? _idTipoProveedor;
        public int? IdTipoProveedor
        {
            get { return _idTipoProveedor; }
            set { _idTipoProveedor = value; }
        }

        private bool _origenSysman;
        public bool OrigenSysman
        {
            get { return _origenSysman; }
            set { _origenSysman = value; }
        }

        private decimal _multiplicadorDePrecio;
        public decimal MultiplicadorDePrecio
        {
            get { return _multiplicadorDePrecio; }
            set { _multiplicadorDePrecio = value; }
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