using System;

namespace Dominio.ProduccionTemporal
{
    /// <summary>
    /// Descripción breve de proProduccionTemporal
    /// </summary>
    public partial class proProduccionTemporal
    {
        public proProduccionTemporal()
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

        private int _idPlanta;
        public int IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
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

        private int? _idEmpacador1;
        public int? IdEmpacador1
        {
            get { return _idEmpacador1; }
            set { _idEmpacador1 = value; }
        }

        private int? _idEmpacador2;
        public int? IdEmpacador2
        {
            get { return _idEmpacador2; }
            set { _idEmpacador2 = value; }
        }

        private int? _idEmpacador3;
        public int? IdEmpacador3
        {
            get { return _idEmpacador3; }
            set { _idEmpacador3 = value; }
        }

        private int? _idProducto;
        public int? IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private int _cajas;
        public int Cajas
        {
            get { return _cajas; }
            set { _cajas = value; }
        }

        private int? _sacosDeJ600;
        public int? SacosDeJ600
        {
            get { return _sacosDeJ600; }
            set { _sacosDeJ600 = value; }
        }

        private TimeSpan? _horaArranque;
        public TimeSpan? HoraArranque
        {
            get { return _horaArranque; }
            set { _horaArranque = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private string _observacion;
        public string Observacion
        {
            get { return _observacion; }
            set { _observacion = value; }
        }

        private decimal? _totalKgMolidos;
        public decimal? TotalKgMolidos
        {
            get { return _totalKgMolidos; }
            set { _totalKgMolidos = value; }
        }

        private decimal? _totalKgVirgenF409;
        public decimal? TotalKgVirgenF409
        {
            get { return _totalKgVirgenF409; }
            set { _totalKgVirgenF409 = value; }
        }

        private decimal? _totalKgVirgenF407;
        public decimal? TotalKgVirgenF407
        {
            get { return _totalKgVirgenF407; }
            set { _totalKgVirgenF407 = value; }
        }

        private decimal? _totalKgColorante;
        public decimal? TotalKgColorante
        {
            get { return _totalKgColorante; }
            set { _totalKgColorante = value; }
        }

        private decimal? _totalKgProcesados;
        public decimal? TotalKgProcesados
        {
            get { return _totalKgProcesados; }
            set { _totalKgProcesados = value; }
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

        private bool _funparm;
        public bool Funparm
        {
            get { return _funparm; }
            set { _funparm = value; }
        }

        private decimal? _desperdicioKgDeMateriaPrimaLamina;
        public decimal? DesperdicioKgDeMateriaPrimaLamina
        {
            get { return _desperdicioKgDeMateriaPrimaLamina; }
            set { _desperdicioKgDeMateriaPrimaLamina = value; }
        }

        private decimal? _desperdicioKgDeMateriaPrimaVasos;
        public decimal? DesperdicioKgDeMateriaPrimaVasos
        {
            get { return _desperdicioKgDeMateriaPrimaVasos; }
            set { _desperdicioKgDeMateriaPrimaVasos = value; }
        }

        private decimal? _desperdicioKgDeMateriaPrimaTorta;
        public decimal? DesperdicioKgDeMateriaPrimaTorta
        {
            get { return _desperdicioKgDeMateriaPrimaTorta; }
            set { _desperdicioKgDeMateriaPrimaTorta = value; }
        }

        private decimal? _desperdicioKgDeEmpaqueBobina;
        public decimal? DesperdicioKgDeEmpaqueBobina
        {
            get { return _desperdicioKgDeEmpaqueBobina; }
            set { _desperdicioKgDeEmpaqueBobina = value; }
        }

        private decimal? _desperdicioKgDeEmpaqueMalo;
        public decimal? DesperdicioKgDeEmpaqueMalo
        {
            get { return _desperdicioKgDeEmpaqueMalo; }
            set { _desperdicioKgDeEmpaqueMalo = value; }
        }

        private decimal? _desperdicioCartonesManejoInterno;
        public decimal? DesperdicioCartonesManejoInterno
        {
            get { return _desperdicioCartonesManejoInterno; }
            set { _desperdicioCartonesManejoInterno = value; }
        }

        private decimal? _insumosNoConformeCartonesDespegado;
        public decimal? InsumosNoConformeCartonesDespegado
        {
            get { return _insumosNoConformeCartonesDespegado; }
            set { _insumosNoConformeCartonesDespegado = value; }
        }

        private decimal? _insumosNoConformeCartonesDecolorado;
        public decimal? InsumosNoConformeCartonesDecolorado
        {
            get { return _insumosNoConformeCartonesDecolorado; }
            set { _insumosNoConformeCartonesDecolorado = value; }
        }

        private decimal? _insumosNoConformeCartonesNumeroDeLote;
        public decimal? InsumosNoConformeCartonesNumeroDeLote
        {
            get { return _insumosNoConformeCartonesNumeroDeLote; }
            set { _insumosNoConformeCartonesNumeroDeLote = value; }
        }

        private decimal? _insumosNoConformeBobinaCantidad;
        public decimal? InsumosNoConformeBobinaCantidad
        {
            get { return _insumosNoConformeBobinaCantidad; }
            set { _insumosNoConformeBobinaCantidad = value; }
        }

        private decimal? _insumosNoConformeBobinaPeso;
        public decimal? InsumosNoConformeBobinaPeso
        {
            get { return _insumosNoConformeBobinaPeso; }
            set { _insumosNoConformeBobinaPeso = value; }
        }

        private decimal? _insumosNoConformeBobinaNumeroDeLote;
        public decimal? InsumosNoConformeBobinaNumeroDeLote
        {
            get { return _insumosNoConformeBobinaNumeroDeLote; }
            set { _insumosNoConformeBobinaNumeroDeLote = value; }
        }

        private bool _insumosNoConformeBobinaOtraBobina;
        public bool InsumosNoConformeBobinaOtraBobina
        {
            get { return _insumosNoConformeBobinaOtraBobina; }
            set { _insumosNoConformeBobinaOtraBobina = value; }
        }

        #endregion
    }
}