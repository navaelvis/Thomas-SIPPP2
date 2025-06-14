namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de FacturaDetalle
    /// </summary>
    public partial class venFacturaDetalle
    {
        public venFacturaDetalle()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _numedocu;
        public string NumeDocu
        {
            get { return _numedocu; }
            set { _numedocu = value; }
        }

        private int _lineNume;
        public int LineNume
        {
            get { return _lineNume; }
            set { _lineNume = value; }
        }

        private string _codiProd;
        public string CodiProd
        {
            get { return _codiProd; }
            set { _codiProd = value; }
        }

        private int _cajas;
        public int Cajas
        {
            get { return _cajas; }
            set { _cajas = value; }
        }

        #endregion
    }
}