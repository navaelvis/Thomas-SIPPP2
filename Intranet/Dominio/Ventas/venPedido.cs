using System;

namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de venPedido
    /// </summary>
    public partial class venPedido
    {
        public venPedido()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _numepedi;
        public string NumeroPedido
        {
            get { return _numepedi; }
            set { _numepedi = value; }
        }

        private string _codiclie;
        public string CodigoCliente
        {
            get { return _codiclie; }
            set { _codiclie = value; }
        }

        private DateTime _fechaPedido;
        public DateTime FechaPedido
        {
            get { return _fechaPedido; }
            set { _fechaPedido = value; }
        }
        #endregion
    }
}