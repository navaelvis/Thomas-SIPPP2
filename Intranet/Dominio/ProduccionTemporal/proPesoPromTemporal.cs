using System;

namespace Dominio.ProduccionTemporal
{
    /// <summary>
    /// Descripción breve de proPesoPromTemporal
    /// </summary>
    public partial class proPesoPromTemporal
    {
        public proPesoPromTemporal()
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

        private int _idProducto;
        public int IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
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

        private decimal? _peso1;
        public decimal? Peso1
        {
            get { return _peso1; }
            set { _peso1 = value; }
        }

        private decimal? _peso2;
        public decimal? Peso2
        {
            get { return _peso2; }
            set { _peso2 = value; }
        }

        private decimal? _peso3;
        public decimal? Peso3
        {
            get { return _peso3; }
            set { _peso3 = value; }
        }

        private decimal? _peso4;
        public decimal? Peso4
        {
            get { return _peso4; }
            set { _peso4 = value; }
        }

        private decimal? _peso5;
        public decimal? Peso5
        {
            get { return _peso5; }
            set { _peso5 = value; }
        }

        private decimal? _peso6;
        public decimal? Peso6
        {
            get { return _peso6; }
            set { _peso6 = value; }
        }

        private decimal? _peso7;
        public decimal? Peso7
        {
            get { return _peso7; }
            set { _peso7 = value; }
        }

        private decimal? _peso8;
        public decimal? Peso8
        {
            get { return _peso8; }
            set { _peso8 = value; }
        }

        private decimal? _peso9;
        public decimal? Peso9
        {
            get { return _peso9; }
            set { _peso9 = value; }
        }

        private decimal? _peso10;
        public decimal? Peso10
        {
            get { return _peso10; }
            set { _peso10 = value; }
        }

        private decimal? _pesoEstuche1;
        public decimal? PesoEstuche1
        {
            get { return _pesoEstuche1; }
            set { _pesoEstuche1 = value; }
        }

        private decimal? _pesoEstuche2;
        public decimal? PesoEstuche2
        {
            get { return _pesoEstuche2; }
            set { _pesoEstuche2 = value; }
        }

        private decimal? _pesoEstuche3;
        public decimal? PesoEstuche3
        {
            get { return _pesoEstuche3; }
            set { _pesoEstuche3 = value; }
        }

        private decimal? _pesoEstuche4;
        public decimal? PesoEstuche4
        {
            get { return _pesoEstuche4; }
            set { _pesoEstuche4 = value; }
        }

        private string _observacion;
        public string Observacion
        {
            get { return _observacion; }
            set { _observacion = value; }
        }

        private TimeSpan? _horaDeMuestra1;
        public TimeSpan? HoraDeMuestra1
        {
            get { return _horaDeMuestra1; }
            set { _horaDeMuestra1 = value; }
        }

        private TimeSpan? _horaDeMuestra2;
        public TimeSpan? HoraDeMuestra2
        {
            get { return _horaDeMuestra2; }
            set { _horaDeMuestra2 = value; }
        }

        private TimeSpan? _horaDeMuestra3;
        public TimeSpan? HoraDeMuestra3
        {
            get { return _horaDeMuestra3; }
            set { _horaDeMuestra3 = value; }
        }

        private TimeSpan? _horaDeMuestra4;
        public TimeSpan? HoraDeMuestra4
        {
            get { return _horaDeMuestra4; }
            set { _horaDeMuestra4 = value; }
        }

        private int? _vasosPorEstuche1;
        public int? VasosPorEstuche1
        {
            get { return _vasosPorEstuche1; }
            set { _vasosPorEstuche1 = value; }
        }

        private int? _vasosPorEstuche2;
        public int? VasosPorEstuche2
        {
            get { return _vasosPorEstuche2; }
            set { _vasosPorEstuche2 = value; }
        }

        private int? _vasosPorEstuche3;
        public int? VasosPorEstuche3
        {
            get { return _vasosPorEstuche3; }
            set { _vasosPorEstuche3 = value; }
        }

        private int? _vasosPorEstuche4;
        public int? VasosPorEstuche4
        {
            get { return _vasosPorEstuche4; }
            set { _vasosPorEstuche4 = value; }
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

        private int? _totalCajas;
        public int? TotalCajas
        {
            get { return _totalCajas; }
            set { _totalCajas = value; }
        }

        private string _usuario;
        public string Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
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