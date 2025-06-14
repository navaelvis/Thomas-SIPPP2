using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comOrdenCompraDetalle
    /// </summary>
    public partial class comOrdenCompraDetalle
    {
        public comOrdenCompraDetalle()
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
        
        private int _idOrdenCompra;
        public int IdOrdenCompra
        {
            get { return _idOrdenCompra; }
            set { _idOrdenCompra = value; }
        }

        private int _numeroItem;
        public int NumeroItem
        {
            get { return _numeroItem; }
            set { _numeroItem = value; }
        }

        private int _idArticulo;
        public int IdArticulo
        {
            get { return _idArticulo; }
            set { _idArticulo = value; }
        }

        private string _codigoArticulo;
        public string CodigoArticulo
        {
            get { return _codigoArticulo; }
            set { _codigoArticulo = value; }
        }

        private decimal _cantidad;
        public decimal Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }

        private double _precioUnitario;
        public double PrecioUnitario
        {
            get { return _precioUnitario; }
            set { _precioUnitario = value; }
        }

        private decimal _multiplicadorDePrecio;
        public decimal MultiplicadorDePrecio
        {
            get { return _multiplicadorDePrecio; }
            set { _multiplicadorDePrecio = value; }
        }

        private decimal? _cantidadRecibida;
        public decimal? CantidadRecibida
        {
            get { return _cantidadRecibida; }
            set { _cantidadRecibida = value; }
        }

        private decimal? _tasaDelDia;
        public decimal? TasaDelDia
        {
            get { return _tasaDelDia; }
            set { _tasaDelDia = value; }
        }

        private string numeroDeCotizacion;
        public string NumeroDeCotizacion
        {
            get { return numeroDeCotizacion; }
            set { numeroDeCotizacion = value; }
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