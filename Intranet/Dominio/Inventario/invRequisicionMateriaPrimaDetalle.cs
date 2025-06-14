namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invRequisicionMateriaPrimaDetalle
    /// </summary>
    public partial class invRequisicionMateriaPrimaDetalle
    {
        public invRequisicionMateriaPrimaDetalle()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idRequisicionMateriaPrima;
        public int IdRequisicionMateriaPrima
        {
            get { return _idRequisicionMateriaPrima; }
            set { _idRequisicionMateriaPrima = value; }
        }

        private int _idMovimiento;
        public int IdMovimiento
        {
            get { return _idMovimiento; }
            set { _idMovimiento = value; }
        }

        #endregion
    }
}