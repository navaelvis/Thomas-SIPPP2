using System;

namespace Dominio.RRHH
{
    /// <summary>
    /// Descripción breve de Trabajador
    /// </summary>
    public partial class rrhhTrabajador
    {
        public rrhhTrabajador()
        {

        }

        #region Campos
        private int _id;
        public int id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigo = "";
        public string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        private string _nombre = "";
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        private string _cedula = "";
        public string Cedula
        {
            get { return _cedula; }
            set { _cedula = value; }
        }

        private string _departamento = "";
        public string Departamento
        {
            get { return _departamento; }
            set { _departamento = value; }
        }

        private string _cargo = "";
        public string Cargo
        {
            get { return _cargo; }
            set { _cargo = value; }
        }

        private string _clase = "";
        public string Clase
        {
            get { return _clase; }
            set { _clase = value; }
        }

        private DateTime _fechaIngreso;
        public DateTime FechaIngreso
        {
            get { return _fechaIngreso; }
            set { _fechaIngreso = value; }
        }

        private long? _idIbix;
        public long? IdIbix
        {
            get { return _idIbix; }
            set { _idIbix = value; }
        }

        private long? _idHandPunch;
        public long? IdHandPunch
        {
            get { return _idHandPunch; }
            set { _idHandPunch = value; }
        }

        private int? _idRol;
        public int? IdRol
        {
            get { return _idRol; }
            set { _idRol = value; }
        }

        private int? _idPlanta;
        public int? IdPlanta
        {
            get { return _idPlanta; }
            set { _idPlanta = value; }
        }

        private int? _idTurno;
        public int? IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
        }

        private bool _activo;
        public bool Activo
        {
            get { return _activo; }
            set
            { 
                _activo = value;
                //if (value)
                //    _fechaDesactivacion = DateTime.Now;
            }
        }

        private DateTime? _fechaDesactivacion;
        public DateTime? FechaDesactivacion
        {
            get { return _fechaDesactivacion; }
            set { _fechaDesactivacion = value; }
        }

        private bool _laminacion;
        public bool Laminacion
        {
            get { return _laminacion; }
            set { _laminacion = value; }
        }

        private bool _termoformado;
        public bool Termoformado
        {
            get { return _termoformado; }
            set { _termoformado = value; }
        }

        private bool _supervisor;
        public bool Supervisor
        {
            get { return _supervisor; }
            set { _supervisor = value; }
        }

        private bool _evaluador;
        public bool Evaluador
        {
            get { return _evaluador; }
            set { _evaluador = value; }
        }

        #endregion
    }
}