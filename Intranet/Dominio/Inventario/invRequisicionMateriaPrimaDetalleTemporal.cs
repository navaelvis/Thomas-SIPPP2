using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invRequisicionMateriaPrimaDetalleTemporal
    /// </summary>
    public partial class invRequisicionMateriaPrimaDetalleTemporal
    {
        public invRequisicionMateriaPrimaDetalleTemporal()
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

        private int? _idSupervisor;
        public int? IdSupervisor
        {
            get { return _idSupervisor; }
            set { _idSupervisor = value; }
        }

        private int? _idOperador;
        public int? IdOperador
        {
            get { return _idOperador; }
            set { _idOperador = value; }
        }

        private int _idMaquina;
        public int IdMaquina
        {
            get { return _idMaquina; }
            set { _idMaquina = value; }
        }

        private string codigoDeMateriaPrima;
        public string CodigoDeMateriaPrima
        {
            get { return codigoDeMateriaPrima; }
            set { codigoDeMateriaPrima = value; }
        }

        private decimal? _numeroDeEstibas;
        public decimal? NumeroDeEstibas
        {
            get { return _numeroDeEstibas; }
            set { _numeroDeEstibas = value; }
        }

        private decimal? _cubigbag;
        public decimal? Cubigbag
        {
            get { return _cubigbag; }
            set { _cubigbag = value; }
        }

        private decimal? _sacos;
        public decimal? Sacos
        {
            get { return _sacos; }
            set { _sacos = value; }
        }

        private decimal _cantidad;
        public decimal Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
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