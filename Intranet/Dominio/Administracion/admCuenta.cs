namespace Dominio.Administracion
{
    public partial class admCuenta
    {
        public admCuenta()
        {

        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idBanco;
        public int IdBanco
        {
            get { return _idBanco; }
            set { _idBanco = value; }
        }

        private string _numeroDeCuenta;
        public string NumeroDeCuenta
        {
            get { return _numeroDeCuenta; }
            set { _numeroDeCuenta = value; }
        }

        private string _tipoDeCuenta;
        public string TipoDeCuenta
        {
            get { return _tipoDeCuenta; }
            set { _tipoDeCuenta = value; }
        }


        #endregion
    }
}
