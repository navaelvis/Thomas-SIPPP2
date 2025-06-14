using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proProduccionEmpacador
    /// </summary>
    public partial class proProduccionEmpacador
    {
        public proProduccionEmpacador()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idProduccion;
        public int IdProduccion
        {
            get { return _idProduccion; }
            set { _idProduccion = value; }
        }

        private int _idTrabajador;
        public int IdTrabajador
        {
            get { return _idTrabajador; }
            set { _idTrabajador = value; }
        }

        private decimal? _cajasProducidas;
        public decimal? CajasProducidas
        {
            get { return _cajasProducidas; }
            set { _cajasProducidas = value; }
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
        #endregion
    }
}