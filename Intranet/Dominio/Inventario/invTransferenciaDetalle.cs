namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invTransferenciaDetalle
    /// </summary>
    public partial class invTransferenciaDetalle
    {
        public invTransferenciaDetalle()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idTransferencia;
        public int IdTransferencia
        {
            get { return _idTransferencia; }
            set { _idTransferencia = value; }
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