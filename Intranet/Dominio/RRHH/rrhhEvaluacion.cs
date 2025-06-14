using System;

namespace Dominio.RRHH
{
    public partial class rrhhEvaluacion
    {
        public rrhhEvaluacion()
        {
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idEvaluador;
        public int IdEvaluador
        {
            get { return _idEvaluador; }
            set { _idEvaluador = value; }
        }

        private int _idPeriodo;
        public int IdPeriodo
        {
            get { return _idPeriodo; }
            set { _idPeriodo = value; }
        }

        private int _idTrabajador;
        public int IdTrabajador
        {
            get { return _idTrabajador; }
            set { _idTrabajador = value; }
        }

        private string _cargo;
        public string Cargo
        {
            get { return _cargo; }
            set { _cargo = value; }
        }

        private int _idNivel;
        public int IdNivel
        {
            get { return _idNivel; }
            set { _idNivel = value; }
        }

        private string _codigoDeNivel;
        public string CodigoDeNivel
        {
            get { return _codigoDeNivel; }
            set { _codigoDeNivel = value; }
        }

        private string _formacion;
        public string Formacion
        {
            get { return _formacion; }
            set { _formacion = value; }
        }

        private string _mejoramiento;
        public string Mejoramiento
        {
            get { return _mejoramiento; }
            set { _mejoramiento = value; }
        }

        private string _desarrollo;
        public string Desarrollo
        {
            get { return _desarrollo; }
            set { _desarrollo = value; }
        }

        private string _aspectosPositivos;
        public string AspectosPositivos
        {
            get { return _aspectosPositivos; }
            set { _aspectosPositivos = value; }
        }

        private string _aspectosFortalecer;
        public string AspectosFortalecer
        {
            get { return _aspectosFortalecer; }
            set { _aspectosFortalecer = value; }
        }

        private string _objetivos;
        public string Objetivos
        {
            get { return _objetivos; }
            set { _objetivos = value; }
        }

        private string _comentarios;
        public string Comentarios
        {
            get { return _comentarios; }
            set { _comentarios = value; }
        }

        private string _codigoDeEvaluacio;
        public string CodigoDeEvaluacion
        {
            get { return _codigoDeEvaluacio; }
            set { _codigoDeEvaluacio = value; }
        }

        private string _departamento;
        public string Departamento
        {
            get { return _departamento; }
            set { _departamento = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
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
