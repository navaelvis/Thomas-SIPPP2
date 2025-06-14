namespace Dominio.SGC
{
    public partial class sgcIndicadorObjetivoEstrategico
    {
        public sgcIndicadorObjetivoEstrategico()
        {

        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idIndicador;
        public int IdIndicador
        {
            get { return _idIndicador; }
            set { _idIndicador = value; }
        }

        private int _idObjetivoEstrategico;
        public int IdObjetivoEstrategico
        {
            get { return _idObjetivoEstrategico; }
            set { _idObjetivoEstrategico = value; }
        }

        #endregion
    }
}
