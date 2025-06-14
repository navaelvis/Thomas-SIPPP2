namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de venEstado
    /// </summary>
    public partial class venEstado
    {
        public venEstado()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _codiEsta;
        public string CodiEsta
        {
            get { return _codiEsta; }
            set { _codiEsta = value; }
        }

        private string _nombEsta;
        public string NombEsta
        {
            get { return _nombEsta; }
            set { _nombEsta = value; }
        }

        #endregion
    }
}