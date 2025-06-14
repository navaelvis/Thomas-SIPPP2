using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de BobinaNoConforme
    /// </summary>
    public partial class proBobinaNoConformeLaminacion
    {
        public proBobinaNoConformeLaminacion()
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

        private int? _idProduccionBobinaTemporal;
        public int? IdProduccionBobinaTemporal
        {
            get { return _idProduccionBobinaTemporal; }
            set { _idProduccionBobinaTemporal = value; }
        }

        private int? _idProduccionBobina;
        public int? IdProduccionBobina
        {
            get { return _idProduccionBobina; }
            set { _idProduccionBobina = value; }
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