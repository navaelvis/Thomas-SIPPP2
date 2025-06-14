using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proTurno
    /// </summary>
    public partial class proTurno
    {
        public proTurno()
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

        private string _codigoTurno;
        public string CodigoTurno
        {
            get { return _codigoTurno; }
            set { _codigoTurno = value; }
        }
        

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private TimeSpan _horaEntrada;
        public TimeSpan HoraEntrada
        {
            get { return _horaEntrada; }
            set { _horaEntrada = value; }
        }

        private TimeSpan _horaSalida;
        public TimeSpan HoraSalida
        {
            get { return _horaSalida; }
            set { _horaSalida = value; }
        }

        private int? _horas;
        public int? Horas
        {
            get { return _horas; }
            set { _horas = value; }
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