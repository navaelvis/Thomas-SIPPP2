namespace Dominio.SGC
{
    public partial class sgcIndicadorObjetivoDeCalidad
    {
        public sgcIndicadorObjetivoDeCalidad()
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

        private int _idObjetivoDeCalidad;
        public int IdObjetivoDeCalidad
        {
            get { return _idObjetivoDeCalidad; }
            set { _idObjetivoDeCalidad = value; }
        }

        #endregion
    }
}
