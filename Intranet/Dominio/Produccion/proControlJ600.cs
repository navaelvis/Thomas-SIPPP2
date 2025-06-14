using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de ControlJ600
    /// </summary>
    public partial class proControlJ600
    {
        public proControlJ600()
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

        private int? _idProduccion;
        public int? IdProduccion
        {
            get { return _idProduccion; }
            set { _idProduccion = value; }
        }

        private decimal? _estibas;
        public decimal? Estibas
        {
            get { return _estibas; }
            set { _estibas = value; }
        }

        private string _numeroDeLote;
        public string NumeroDeLote
        {
            get { return _numeroDeLote; }
            set { _numeroDeLote = value; }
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