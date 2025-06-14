namespace Dominio.ProduccionTemporal
{
    /// <summary>
    /// Descripción breve de proProduccionTemporal
    /// </summary>
    public partial class proAyudanteDeLinea
    {
        public proAyudanteDeLinea()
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

        private string _empacador;
        public string Empacador
        {
            get { return _empacador; }
            set { _empacador = value; }
        }

        private int _idProduccionTemporal;
        public int IdProduciconTemporal
        {
            get { return _idProduccionTemporal; }
            set { _idProduccionTemporal = value; }
        }

        private int? _idProduccion;
        public int? IdProduccion
        {
            get { return _idProduccion; }
            set { _idProduccion = value; }
        }

        #endregion
    }
}