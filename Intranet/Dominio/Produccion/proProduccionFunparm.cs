using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proProduccionFunparm
    /// </summary>
    public partial class proProduccionFunparm
    {
        public proProduccionFunparm()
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

        private int _cajasProducidas;
        public int CajasProducidas
        {
            get { return _cajasProducidas; }
            set { _cajasProducidas = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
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

        private int? _idPlanta;
        public int? IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
        }

        #endregion
    }
}