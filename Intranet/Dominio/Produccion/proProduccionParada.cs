using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proProduccionParada
    /// </summary>
    public partial class proProduccionParada
    {
        public proProduccionParada()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region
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

        private int _idCausaParada;
        public int IdCausaParada
        {
            get { return _idCausaParada; }
            set { _idCausaParada = value; }
        }

        private double? _tiempoParada;
        public double? TiempoParada
        {
            get { return _tiempoParada; }
            set { _tiempoParada = value; }
        }

        private int? _cajasAfectadas;
        public int? CajasAfectadas
        {
            get { return _cajasAfectadas; }
            set { _cajasAfectadas = value; }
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

        private DateTime? _horaParada;
        public DateTime? HoraParada
        {
            get { return _horaParada; }
            set { _horaParada = value; }
        }

        private string _observacion;
        public string Observacion
        {
            get { return _observacion; }
            set { _observacion = value; }
        }

        #endregion
    }
}