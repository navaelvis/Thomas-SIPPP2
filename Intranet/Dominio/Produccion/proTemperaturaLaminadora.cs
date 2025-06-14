using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proTemperaturaLaminadora
    /// </summary>
    public partial class proTemperaturaLaminadora
    {
        public proTemperaturaLaminadora()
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

        private int _idLaminadora;
        public int IdLaminadora
        {
            get { return _idLaminadora; }
            set { _idLaminadora = value; }
        }

        private int _idOperador;
        public int IdOperador
        {
            get { return _idOperador; }
            set { _idOperador = value; }
        }

        private decimal? _tunelZona1;
        public decimal? TunelZona1
        {
            get { return _tunelZona1; }
            set { _tunelZona1 = value; }
        }

        private decimal? _tunelZona2;
        public decimal? TunelZona2
        {
            get { return _tunelZona2; }
            set { _tunelZona2 = value; }
        }

        private decimal? _tunelZona3;
        public decimal? TunelZona3
        {
            get { return _tunelZona3; }
            set { _tunelZona3 = value; }
        }

        private decimal? _tunelZona4;
        public decimal? TunelZona4
        {
            get { return _tunelZona4; }
            set { _tunelZona4 = value; }
        }

        private decimal? _tunelZona5;
        public decimal? TunelZona5
        {
            get { return _tunelZona5; }
            set { _tunelZona5 = value; }
        }

        private decimal? _platoZona1;
        public decimal? PlatoZona1
        {
            get { return _platoZona1; }
            set { _platoZona1 = value; }
        }

        private decimal? _platoZona2;
        public decimal? PlatoZona2
        {
            get { return _platoZona2; }
            set { _platoZona2 = value; }
        }

        private decimal? _platoZona3;
        public decimal? PlatoZona3
        {
            get { return _platoZona3; }
            set { _platoZona3 = value; }
        }

        private decimal? _platoZona4;
        public decimal? PlatoZona4
        {
            get { return _platoZona4; }
            set { _platoZona4 = value; }
        }

        private decimal? _platoZona5;
        public decimal? PlatoZona5
        {
            get { return _platoZona5; }
            set { _platoZona5 = value; }
        }

        private decimal? _cabezalZona1;
        public decimal? CabezalZona1
        {
            get { return _cabezalZona1; }
            set { _cabezalZona1 = value; }
        }

        private decimal? _cabezalZona2;
        public decimal? CabezalZona2
        {
            get { return _cabezalZona2; }
            set { _cabezalZona2 = value; }
        }

        private decimal? _cabezalZona3;
        public decimal? CabezalZona3
        {
            get { return _cabezalZona3; }
            set { _cabezalZona3 = value; }
        }

        private decimal? _cabezalZona4;
        public decimal? CabezalZona4
        {
            get { return _cabezalZona4; }
            set { _cabezalZona4 = value; }
        }

        private decimal? _cabezalZona5;
        public decimal? CabezalZona5
        {
            get { return _cabezalZona5; }
            set { _cabezalZona5 = value; }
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