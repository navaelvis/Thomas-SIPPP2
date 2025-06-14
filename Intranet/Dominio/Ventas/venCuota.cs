namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de Cuota
    /// </summary>
    public partial class venCuota
    {
        public venCuota()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _codiRuta;
        public string CodiRuta
        {
            get { return _codiRuta; }
            set { _codiRuta = value; }
        }

        private string _codiProd;
        public string CodiProd
        {
            get { return _codiProd; }
            set { _codiProd = value; }
        }

        private int _cuotaProducto;
        public int CuotaProducto
        {
            get { return _cuotaProducto; }
            set { _cuotaProducto = value; }
        }

        private int _cuotaActivacion;
        public int CuotaActivacion
        {
            get { return _cuotaActivacion; }
            set { _cuotaActivacion = value; }
        }

        #endregion
    }
}