namespace Dominio.SGC
{
    public partial class sgcIndiceGlobalHistorico
    {
        public sgcIndiceGlobalHistorico()
        {

        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _periodo;
        public string Periodo
        {
            get { return _periodo; }
            set { _periodo = value; }
        }

        private decimal _valor;
        public decimal Valor
        {
            get { return _valor; }
            set { _valor = value; }
        }

        #endregion
    }
}
