namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de TipoCliente
    /// </summary>
    public partial class venTipoCliente
    {
        public venTipoCliente()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _tipoClie;
        public string TipoClie
        {
            get { return _tipoClie; }
            set { _tipoClie = value; }
        }

        private string _nombreTipoCliente;
        public string NombreTipoCliente
        {
            get { return _nombreTipoCliente; }
            set { _nombreTipoCliente = value; }
        }

        #endregion
    }
}