using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proProduccionBobinas
    /// </summary>
    public partial class proProduccionBobinas
    {
        public proProduccionBobinas()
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

        private DateTime _fechaCreacion;
        public DateTime FechaCreacion
        {
            get { return _fechaCreacion; }
            set { _fechaCreacion = value; }
        }

        private DateTime _fechaModificacion;
        public DateTime FechaModificacion
        {
            get { return _fechaModificacion; }
            set { _fechaModificacion = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private int _idLaminadora;
        public int IdLaminadora
        {
            get { return _idLaminadora; }
            set { _idLaminadora = value; }
        }

        private int _idTurno;
        public int IdTurno
        {
            get { return _idTurno; }
            set { _idTurno = value; }
        }

        private string _usuario;
        public string Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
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

        private int? _idTipoMateriaPrima;
        public int? IdTipoMateriaPrima
        {
            get { return _idTipoMateriaPrima; }
            set { _idTipoMateriaPrima = value; }
        }

        private decimal? _estibasSacadas;
        public decimal? EstibasSacadas
        {
            get { return _estibasSacadas; }
            set { _estibasSacadas = value; }
        }

        private decimal? _sacosUtilizados;
        public decimal? SacosUtilizados
        {
            get { return _sacosUtilizados; }
            set { _sacosUtilizados = value; }
        }

        private decimal? _sacosColorante;
        public decimal? SacosColorante
        {
            get { return _sacosColorante; }
            set { _sacosColorante = value; }
        }

        private decimal? _molido;
        public decimal? Molido
        {
            get { return _molido; }
            set { _molido = value; }
        }

        private decimal? _virgen;
        public decimal? Virgen
        {
            get { return _virgen; }
            set { _virgen = value; }
        }

        private string _observacion;
        public string Observacion
        {
            get { return _observacion; }
            set { _observacion = value; }
        }

        #endregion
    }
}