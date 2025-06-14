namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invAjusteMateriaPrimaDetalle
    /// </summary>
    public partial class invAjusteMateriaPrimaDetalle
    {
        public invAjusteMateriaPrimaDetalle()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idAjusteMateriaPrima;
        public int IdAjusteMateriaPrima
        {
            get { return _idAjusteMateriaPrima; }
            set { _idAjusteMateriaPrima = value; }
        }

        private int _idMovimientoMateriaPrima;
        public int IdMovimientoMateriaPrima
        {
            get { return _idMovimientoMateriaPrima; }
            set { _idMovimientoMateriaPrima = value; }
        }

        #endregion
    }
}