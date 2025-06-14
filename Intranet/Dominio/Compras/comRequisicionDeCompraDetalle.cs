namespace Dominio.Compras
{
    public partial class comRequisicionDeCompraDetalle
    {
        public comRequisicionDeCompraDetalle()
        { }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _idRequisicion;
        public int IdRequisicion
        {
            get { return _idRequisicion; }
            set { _idRequisicion = value; }
        }

        private string _referencia;
        public string Referencia
        {
            get { return _referencia; }
            set { _referencia = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private decimal _cantidad;
        public decimal Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }

        private bool _requiereVerificacion;
        public bool RequiereVerificacion
        {
            get { return _requiereVerificacion; }
            set { _requiereVerificacion = value; }
        }

        private bool _requiereCertificado;
        public bool RequiereCertificado
        {
            get { return _requiereCertificado; }
            set { _requiereCertificado = value; }
        }

        #endregion
    }
}
