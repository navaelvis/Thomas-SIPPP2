namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proLoteJ600
    /// </summary>
    public partial class proLoteJ600
    {
        public proLoteJ600()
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

        private int? _idProduccion;
        public int? IdProduccion
        {
            get { return _idProduccion; }
            set { _idProduccion = value; }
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

        private int _idProduccionTemporal;
        public int IdProduccionTemporal
        {
            get { return _idProduccionTemporal; }
            set { _idProduccionTemporal = value; }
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