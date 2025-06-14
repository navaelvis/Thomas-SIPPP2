namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de Despachador
    /// </summary>
    public partial class venDespachador
    {
        public venDespachador()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _codiDesp;
        public string CodiDesp
        {
            get { return _codiDesp; }
            set { _codiDesp = value; }
        }

        private string _nombDesp;
        public string NombDesp
        {
            get { return _nombDesp; }
            set { _nombDesp = value; }
        }

        #endregion
    }
}