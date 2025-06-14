using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proProduccion
    /// </summary>
    public partial class proProduccion
    {
        public proProduccion()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public proProduccion(int pId, int pIdProducto, int pIdTurno, int pCajasBulto, bool pRealPlan, int pIdPlanta, DateTime pFecha, double pPeso, int pIdRecurso, int pIdSupervisor)
        {
            _id = pId;
            _idProducto = pIdProducto;
            _idTurno = pIdTurno;
            _cajasBulto = pCajasBulto;
            _realPlan = pRealPlan;
            _idPlanta = pIdPlanta;
            _fecha = pFecha;
            _peso = pPeso;
            _idProduccionEmpacador = pIdRecurso;
            _idSupervisor = pIdSupervisor;
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int? _idProducto;
        public int? IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private int _idTurno;
        public int IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
        }

        private int _cajasBulto;
        public int CajasBulto
        {
            get { return _cajasBulto; }
            set { _cajasBulto = value; }
        }

        private bool _realPlan;
        public bool RealPlan
        {
            get { return _realPlan; }
            set { _realPlan = value; }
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

        private double? _peso;
        public double? Peso
        {
            get { return _peso; }
            set { _peso = value; }
        }

        private int? _idProduccionEmpacador;
        public int? IdProduccionEmpacador
        {
            get { return _idProduccionEmpacador; }
            set { _idProduccionEmpacador = value; }
        }

        private int? _idSupervisor;
        public int? IdSupervisor
        {
            get { return _idSupervisor; }
            set { _idSupervisor = value; }
        }

        private int? _idOperador;
        public int? IdOperador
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

        private int _idMaquina;
        public int IdMaquina
        {
            get { return _idMaquina; }
            set { _idMaquina = value; }
        }

        private int? _idMolde;
        public int? IdMolde
        {
            get { return _idMolde; }
            set { _idMolde = value; }
        }

        private string _observacion;
        public string Observacion
        {
            get { return _observacion; }
            set { _observacion = value; }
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

        private decimal? _ciclosMin;
        public decimal? CiclosMin
        {
            get { return _ciclosMin; }
            set { _ciclosMin = value; }
        }

        private decimal? _tolerancia;
        public decimal? Tolerancia
        {
            get { return _tolerancia; }
            set { _tolerancia = value; }
        }

        private TimeSpan? _horaDeArranque;
        public TimeSpan? HoraDeArranque
        {
            get { return _horaDeArranque; }
            set { _horaDeArranque = value; }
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