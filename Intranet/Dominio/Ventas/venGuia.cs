using System;

namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de Guia
    /// </summary>
    public partial class venGuia
    {
        public venGuia()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _numeGuia;
        public string NumeGuia
        {
            get { return _numeGuia; }
            set { _numeGuia = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private string _choferes;
        public string Choferes
        {
            get { return _choferes; }
            set { _choferes = value; }
        }

        #endregion
    }
}