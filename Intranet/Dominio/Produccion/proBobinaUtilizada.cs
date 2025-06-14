using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de BobinaUtilizada
    /// </summary>
    public partial class proBobinaUtilizada
    {
        public proBobinaUtilizada()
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

        private string _numeroBobina;
        public string NumeroBobina
        {
            get { return _numeroBobina; }
            set { _numeroBobina = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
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

        private int _idOperador;
        public int IdOperador
        {
            get { return _idOperador; }
            set { _idOperador = value; }
        }

        private int? _idOperador2;
        public int? IdOperador2
        {
            get { return _idOperador2; }
            set { _idOperador2 = value; }
        }

        private int? _idOperador3;
        public int? IdOperador3
        {
            get { return _idOperador3; }
            set { _idOperador3 = value; }
        }

        private decimal? _anchoDeLamina;
        public decimal? AnchoDeLamina
        {
            get { return _anchoDeLamina; }
            set { _anchoDeLamina = value; }
        }

        private decimal? _espesor;
        public decimal? Espesor
        {
            get { return _espesor; }
            set { _espesor = value; }
        }

        private decimal? _diametro;
        public decimal? Diametro
        {
            get { return _diametro; }
            set { _diametro = value; }
        }

        private bool _pnc;
        public bool PNC
        {
            get { return _pnc; }
            set { _pnc = value; }
        }

        private DateTime _fechaDeBobina;
        public DateTime FechaDeBobina
        {
            get { return _fechaDeBobina; }
            set { _fechaDeBobina = value; }
        }

        private int _idTurnoDeBobina;
        public int IdTurnoDeBobina
        {
            get { return _idTurnoDeBobina; }
            set { _idTurnoDeBobina = value; }
        }

        private int _idOperadorDeBobina;
        public int IdOperadorDeBobina
        {
            get { return _idOperadorDeBobina; }
            set { _idOperadorDeBobina = value; }
        }

        private decimal? _pesoCaja;
        public decimal? PesoCaja
        {
            get { return _pesoCaja; }
            set { _pesoCaja = value; }
        }

        private int? _idProduccion;
        public int? IdProduccion
        {
            get { return _idProduccion; }
            set { _idProduccion = value; }
        }

        private bool _aprobado;
        public bool Aprobado
        {
            get { return _aprobado; }
            set { _aprobado = value; }
        }

        private string _usuarioQueAprueba;
        public string UsuarioQueAprueba
        {
            get { return _usuarioQueAprueba; }
            set { _usuarioQueAprueba = value; }
        }

        private TimeSpan? _horaDeRollo;
        public TimeSpan? HoraDeRollo
        {
            get { return _horaDeRollo; }
            set { _horaDeRollo = value; }
        }

        private int? _produccionDeRollo;
        public int? ProduccionDeRollo
        {
            get { return _produccionDeRollo; }
            set { _produccionDeRollo = value; }
        }

        private TimeSpan? _horaDeParada;
        public TimeSpan? HoraDeParada
        {
            get { return _horaDeParada; }
            set { _horaDeParada = value; }
        }

        private int? _tiempoDeParada;
        public int? TiempoDeParada
        {
            get { return _tiempoDeParada; }
            set { _tiempoDeParada = value; }
        }

        private bool _continuidadDeBobina;
        public bool ContinuidadDeBobina
        {
            get { return _continuidadDeBobina; }
            set { _continuidadDeBobina = value; }
        }

        private bool _finDeLamina;
        public bool FinDeLamina
        {
            get { return _finDeLamina; }
            set { _finDeLamina = value; }
        }

        private bool _cambioPorDefecto;
        public bool CambioPorDefecto
        {
            get { return _cambioPorDefecto; }
            set { _cambioPorDefecto = value; }
        }

        private bool _concesion;
        public bool Concesion
        {
            get { return _concesion; }
            set { _concesion = value; }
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