namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proProduccionBobinasMateriaPrima
    /// </summary>
    public partial class proProduccionBobinasMateriaPrima
    {
        public proProduccionBobinasMateriaPrima()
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

        private int? _idProduccionBobina;
        public int? IdProduccionBobina
        {
            get { return _idProduccionBobina; }
            set { _idProduccionBobina = value; }
        }

        private int? _idMateriaPrima;
        public int? IdMateriaPrima
        {
            get { return _idMateriaPrima; }
            set { _idMateriaPrima = value; }
        }

        private decimal? _sacos;
        public decimal? Sacos
        {
            get { return _sacos; }
            set { _sacos = value; }
        }

        private decimal? _estibasUtilizadas;
        public decimal? EstibasUtilizadas
        {
            get { return _estibasUtilizadas; }
            set { _estibasUtilizadas = value; }
        }

        private string _numeroDeLote;
        public string NumeroDeLote
        {
            get { return _numeroDeLote; }
            set { _numeroDeLote = value; }
        }

        private int? _idLote;
        public int? IdLote
        {
            get { return _idLote; }
            set { _idLote = value; }
        }

        private int? _idProduccionBobinaTemporal;
        public int? IdProduccionBobinaTemporal
        {
            get { return _idProduccionBobinaTemporal; }
            set { _idProduccionBobinaTemporal = value; }
        }

        #endregion
    }
}