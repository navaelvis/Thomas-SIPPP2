namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de Ruta
    /// </summary>
    public partial class venRuta
    {
        public venRuta()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _codigoRuta;
        public string CodigoRuta
        {
            get { return _codigoRuta; }
            set { _codigoRuta = value; }
        }

        private string _nombreRuta;
        public string NombreRuta
        {
            get { return _nombreRuta; }
            set { _nombreRuta = value; }
        }

        private string _codigoSupervisor;
        public string CodigoSupervisor
        {
            get { return _codigoSupervisor; }
            set { _codigoSupervisor = value; }
        }

        private string _nombreVendedor;
        public string NombreVendedor
        {
            get { return _nombreVendedor; }
            set { _nombreVendedor = value; }
        }

        private string _email;
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        private string _televend;
        public string Televend
        {
            get { return _televend; }
            set { _televend = value; }
        }

        #endregion
    }
}