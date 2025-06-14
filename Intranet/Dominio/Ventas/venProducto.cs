namespace Dominio.Ventas
{
    public partial class venProducto
    {
        #region Campos
        private string codiProd;
        public string CodiProd
        {
            get { return codiProd; }
            set { codiProd = value; }
        }

        private string descProd;
        public string DescProd
        {
            get { return descProd; }
            set { descProd = value; }
        }

        private string codiSubg;
        public string CodiSubg
        {
            get { return codiSubg; }
            set { codiSubg = value; }
        }

        private string codiQuak;
        public string CodiQuak
        {
            get { return codiQuak; }
            set { codiQuak = value; }
        }

        private int _cajaPale;
        public int CajaPale
        {
            get { return _cajaPale; }
            set { _cajaPale = value; }
        }
        #endregion
    }
}
