using System;

namespace Dominio.RRHH
{
    public partial class rrhhPeriodo
    {
        public rrhhPeriodo()
        {
        }

        #region
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigoDePeriodo;
        public string CodigoDePeriodo
        {
            get { return _codigoDePeriodo; }
            set { _codigoDePeriodo = value; }
        }

        private int _mes;
        public int Mes
        {
            get { return _mes; }
            set { _mes = value; }
        }

        private int _ano;
        public int Ano
        {
            get { return _ano; }
            set { _ano = value; }
        }

        private bool _activo;
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; }
        }

        private string _desde;
        public string Desde
        {
            get { return _desde; }
            set { _desde = value; }
        }

        private string _hasta;
        public string Hasta
        {
            get { return _hasta; }
            set { _hasta = value; }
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
