namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invRequisicionDetalle
    /// </summary>
    public partial class invRequisicionDetalle
    {
        public invRequisicionDetalle()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idRequisicion;
        public int IdRequisicion
        {
            get { return _idRequisicion; }
            set { _idRequisicion = value; }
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