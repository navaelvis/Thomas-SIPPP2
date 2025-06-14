using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proPesoPromedio
    /// </summary>
    public partial class proPesoPromedio
    {
        public proPesoPromedio()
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

        private int _idProduccion;
        public int IdProduccion
        {
            get { return _idProduccion; }
            set { _idProduccion = value; }
        }

        private int _pesaje;
        public int Pesaje
        {
            get { return _pesaje; }
            set { _pesaje = value; }
        }

        private decimal _peso;
        public decimal Peso
        {
            get { return _peso; }
            set { _peso = value; }
        }

        private DateTime? _fechaCreacion;
        public DateTime? FechaCreacion
        {
            get { return _fechaCreacion; }
            set { _fechaCreacion = value; }
        }

        private DateTime? _fechaModificacion;
        public DateTime? FechaModificacion
        {
            get { return _fechaModificacion; }
            set { _fechaModificacion = value; }
        }

        private bool? _funparm;
        public bool? Funparm
        {
            get { return _funparm; }
            set { _funparm = value; }
        }

        #endregion
    }
}