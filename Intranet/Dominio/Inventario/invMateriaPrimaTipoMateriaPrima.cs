namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invMateriaPrimaTipoMateriaPrima
    /// </summary>
    public partial class invMateriaPrimaTipoMateriaPrima
    {
        public invMateriaPrimaTipoMateriaPrima()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idTipoMateriaPrima;
        public int IdTipoMateriaPrima
        {
            get { return _idTipoMateriaPrima; }
            set { _idTipoMateriaPrima = value; }
        }

        private int _idMateriaPrima;
        public int IdMateriaPrima
        {
            get { return _idMateriaPrima; }
            set { _idMateriaPrima = value; }
        }

        #endregion
    }
}