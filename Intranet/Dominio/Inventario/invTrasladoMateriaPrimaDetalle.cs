namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invTrasladoMateriaPrimaDetalle
    /// </summary>
    public partial class invTrasladoMateriaPrimaDetalle
    {
        public invTrasladoMateriaPrimaDetalle()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idTrasladoMateriaPrima;
        public int IdTrasladoMateriaPrima
        {
            get { return _idTrasladoMateriaPrima; }
            set { _idTrasladoMateriaPrima = value; }
        }

        private int _idMovimientoMateriaPrimaEntrada;
        public int IdMovimientoMateriaPrimaEntrada
        {
            get { return _idMovimientoMateriaPrimaEntrada; }
            set { _idMovimientoMateriaPrimaEntrada = value; }
        }

        private int _idMovimientoMateriaPrimaSalida;
        public int IdMovimientoMateriaPrimaSalida
        {
            get { return _idMovimientoMateriaPrimaSalida; }
            set { _idMovimientoMateriaPrimaSalida = value; }
        }

        private int _idTipoMateriaPrima;
        public int IdTipoMateriaPrima
        {
            get { return _idTipoMateriaPrima; }
            set { _idTipoMateriaPrima = value; }
        }

        private int _numeroItem;
        public int NumeroItem
        {
            get { return _numeroItem; }
            set { _numeroItem = value; }
        }

        private decimal _estibas;
        public decimal Estibas
        {
            get { return _estibas; }
            set { _estibas = value; }
        }

        private decimal _sacos;
        public decimal Sacos
        {
            get { return _sacos; }
            set { _sacos = value; }
        }

        private decimal _cubigbag;
        public decimal Cubigbag
        {
            get { return _cubigbag; }
            set { _cubigbag = value; }
        }

        private decimal _cantidad;
        public decimal Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }

        private int _idLote;
        public int IdLote
        {
            get { return _idLote; }
            set { _idLote = value; }
        }

        #endregion
    }
}