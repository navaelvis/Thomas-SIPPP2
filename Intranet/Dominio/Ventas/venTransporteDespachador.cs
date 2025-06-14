namespace Dominio.Ventas
{
    public partial class venTransporteDespachador
    {
        public venTransporteDespachador()
        {
        }

        #region
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idTransporte;
        public int IdTransporte
        {
            get { return _idTransporte; }
            set { _idTransporte = value; }
        }

        private string _codiDesp;
        public string CodiDesp
        {
            get { return _codiDesp; }
            set { _codiDesp = value; }
        }
        #endregion
    }
}
