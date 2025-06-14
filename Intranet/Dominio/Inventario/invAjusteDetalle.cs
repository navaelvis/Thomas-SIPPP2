namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invAjusteDetalle
    /// </summary>
    public partial class invAjusteDetalle
    {
        public invAjusteDetalle()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _idAjuste;
        public int IdAjuste
        {
            get { return _idAjuste; }
            set { _idAjuste = value; }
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