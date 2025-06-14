using System;

namespace Dominio.General
{
    /// <summary>
    /// Descripción breve de genAlerta
    /// </summary>
    public partial class genAlerta
    {
        public genAlerta()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _userName;
        public string UserName
        {
            get { return _userName; }
            set { _userName = value; }
        }

        private DateTime _ultimaAlertaDeCompra;
        public DateTime UltimaAlertaDeCompra
        {
            get { return _ultimaAlertaDeCompra; }
            set { _ultimaAlertaDeCompra = value; }
        }


        #endregion
    }
}