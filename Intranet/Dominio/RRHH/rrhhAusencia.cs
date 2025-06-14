using System;

namespace Dominio.RRHH
{
    /// <summary>
    /// Descripción breve de rrhhAusencia
    /// </summary>
    public partial class rrhhAusencia
    {
        public rrhhAusencia()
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

        private int? _idPlanta;
        public int? IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
        }

        private int? _idTipoAusencia;
        public int? IdTipoAusencia
        {
            get { return _idTipoAusencia; }
            set { _idTipoAusencia = value; }
        }

        private int? _idTurno;
        public int? IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
        }

        private int _idTrabajador;
        public int IdTrabajador
        {
            get { return _idTrabajador; }
            set { _idTrabajador = value; }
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