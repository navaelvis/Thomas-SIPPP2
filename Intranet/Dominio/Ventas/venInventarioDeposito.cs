namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de InventarioDeposito
    /// </summary>
    public partial class venInventarioDeposito
    {
        public venInventarioDeposito()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _codiProd;
        public string CodiProd
        {
            get { return _codiProd; }
            set { _codiProd = value; }
        }

        private string _codiDepo;
        public string CodiDepo
        {
            get { return _codiDepo; }
            set { _codiDepo = value; }
        }

        private decimal _cantidad;
        public decimal Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }
        #endregion
    }
}