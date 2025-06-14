using System;

namespace Dominio.ProduccionTemporal
{
    public partial class proProduccionPorLineaPP2
    {
        public proProduccionPorLineaPP2()
        {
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

        private int _idTuno;
        public int IdTurno
        {
            get { return _idTuno; }
            set { _idTuno = value; }
        }

        private int? _idOperador;
        public int? IdOperador
        {
            get { return _idOperador; }
            set { _idOperador = value; }
        }

        private int? _idSupervisor;
        public int? IdSupervisor
        {
            get { return _idSupervisor; }
            set { _idSupervisor = value; }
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

        private int _cantidadDeCajas;
        public int CantidadDeCajas
        {
            get { return _cantidadDeCajas; }
            set { _cantidadDeCajas = value; }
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
