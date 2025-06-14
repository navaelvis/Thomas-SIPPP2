using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proCalendario
    /// </summary>
    public partial class proCalendario
    {
        public proCalendario()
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

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private bool _laborable;
        public bool Laborable
        {
            get { return _laborable; }
            set { _laborable = value; }
        }
        
        #endregion
    }
}