using System.Collections.Generic;

namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de Cliente
    /// </summary>
    public partial class venCliente
    {
        public venCliente()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _codigoCliente;
        public string CodigoCliente
        {
            get { return _codigoCliente; }
            set { _codigoCliente = value; }
        }

        private string _nombreCliente;
        public string NombreCliente
        {
            get { return _nombreCliente; }
            set { _nombreCliente = value; }
        }

        private string _tipoClie;
        public string TipoClie
        {
            get { return _tipoClie; }
            set { _tipoClie = value; }
        }

        private string _codigoRuta;
        public string CodigoRuta
        {
            get { return _codigoRuta; }
            set { _codigoRuta = value; }
        }

        private string _codiGcli;
        public string CodiGcli
        {
            get { return _codiGcli; }
            set { _codiGcli = value; }
        }

        private string _codiEsta;
        public string CodiEsta
        {
            get { return _codiEsta; }
            set { _codiEsta = value; }
        }

        private int _diasCred;
        public int DiasCred
        {
            get { return _diasCred; }
            set { _diasCred = value; }
        }

        private string _email1;
        public string Email1
        {
            get { return _email1; }
            set { _email1 = value; }
        }

        private string _email2;
        public string Email2
        {
            get { return _email2; }
            set { _email2 = value; }
        }

        private List<venRuta> _rutas = new List<venRuta>();
        public List<venRuta> Rutas
        {
            get { return _rutas; }
            set { _rutas = value; }
        }

        #endregion
    }
}