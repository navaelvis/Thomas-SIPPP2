namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proLotePS
    /// </summary>
    public partial class proLotePS
    {
        public proLotePS()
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

        private int _idLote;
        public int IdLote
        {
            get { return _idLote; }
            set { _idLote = value; }
        }

        private string _codigoLote;
        public string CodigoLote
        {
            get { return _codigoLote; }
            set { _codigoLote = value; }
        }

        private int _idProduccionBobinaTemporal;
        public int IdProduccionBobinaTemporal
        {
            get { return _idProduccionBobinaTemporal; }
            set { _idProduccionBobinaTemporal = value; }
        }

        private int _numeroEstibas;
        public int NumeroEstibas
        {
            get { return _numeroEstibas; }
            set { _numeroEstibas = value; }
        }

        #endregion
    }
}