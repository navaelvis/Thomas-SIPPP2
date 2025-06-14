using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proMaquinaProductoPrograma
    /// </summary>
    public partial class proMaquinaProductoPrograma
    {
        public proMaquinaProductoPrograma()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idMaquina;
        public int IdMaquina
        {
            get { return _idMaquina; }
            set { _idMaquina = value; }
        }

        private int _idProducto;
        public int IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private int _capacidadT1;
        public int CapacidadT1
        {
            get { return _capacidadT1; }
            set { _capacidadT1 = value; }
        }

        private int _capacidadT2;
        public int CapacidadT2
        {
            get { return _capacidadT2; }
            set { _capacidadT2 = value; }
        }

        private int _capacidadT3;
        public int CapacidadT3
        {
            get { return _capacidadT3; }
            set { _capacidadT3 = value; }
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

        private decimal? _velocidadTrabajo;
        public decimal? VelocidadTrabajo
        {
            get { return _velocidadTrabajo; }
            set { _velocidadTrabajo = value; }
        }

        #endregion
    }
}