using System;

namespace Dominio.Produccion
{
    public partial class proParametroEmpacadora
    {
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

        private decimal? _soldaduraTransversal;
        public decimal? SoldaduraTransversal
        {
            get { return _soldaduraTransversal; }
            set { _soldaduraTransversal = value; }
        }

        private decimal? _soldaduraLateral;
        public decimal? SoldaduraLateral
        {
            get { return _soldaduraLateral; }
            set { _soldaduraLateral = value; }
        }

        private decimal? _velocidadDeEmpracadora;
        public decimal? VelocidadDeEmpacadora
        {
            get { return _velocidadDeEmpracadora; }
            set { _velocidadDeEmpracadora = value; }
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
