using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comRecepcion
    /// </summary>
    public partial class comRecepcion
    {
        public comRecepcion()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _codigoRecepcion;
        public string CodigoRecepcion
        {
            get { return _codigoRecepcion; }
            set { _codigoRecepcion = value; }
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

        private string _numeroDeLote;
        public string NumeroDeLote
        {
            get { return _numeroDeLote; }
            set { _numeroDeLote = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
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