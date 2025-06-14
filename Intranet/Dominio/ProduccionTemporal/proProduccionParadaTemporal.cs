using System;

namespace Dominio.ProduccionTemporal
{
    /// <summary>
    /// Descripción breve de proProduccionParadaTemporal
    /// </summary>
    public partial class proProduccionParadaTemporal
    {
        public proProduccionParadaTemporal()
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

        private int _idTurno;
        public int IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
        }

        private int _idMaquina;
        public int IdMaquina
        {
            get { return _idMaquina; }
            set { _idMaquina = value; }
        }

        private int _idCausaParada;
        public int IdCausaParada
        {
            get { return _idCausaParada; }
            set { _idCausaParada = value; }
        }
        
        private int _idOperador;
        public int IdOperador
        {
            get { return _idOperador; }
            set { _idOperador = value; }
        }

        private string _observacion;
        public string Observacion
        {
            get { return _observacion; }
            set { _observacion = value; }
        }

        private TimeSpan? _horaArranque;
        public TimeSpan? HoraArranque
        {
            get { return _horaArranque; }
            set { _horaArranque = value; }
        }

        private TimeSpan _horaParada;
        public TimeSpan HoraParada
        {
            get { return _horaParada; }
            set { _horaParada = value; }
        }

        private int? _tiempoParada;
        public int? TiempoParada
        {
            get { return _tiempoParada; }
            set { _tiempoParada = value; }
        }

        private int _idPlanta;
        public int IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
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

        private string _usuario;
        public string Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
        }

        #endregion
    }
}