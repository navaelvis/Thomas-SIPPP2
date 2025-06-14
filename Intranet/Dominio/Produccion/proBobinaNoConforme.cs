using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de BobinaNoConforme
    /// </summary>
    public partial class proBobinaNoConforme
    {
        public proBobinaNoConforme()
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

        private int? _idProduccion;
        public int? IdProduccion
        {
            get { return _idProduccion; }
            set { _idProduccion = value; }
        }

        private string _numeroDeBobina;
        public string NumeroDeBobina
        {
            get { return _numeroDeBobina; }
            set { _numeroDeBobina = value; }
        }

        private string _caracteristica;
        public string Caracteristica
        {
            get { return _caracteristica; }
            set { _caracteristica = value; }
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