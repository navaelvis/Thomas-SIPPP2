namespace Dominio.SGC
{
    /// <summary>
    /// Descripción breve de sgcAccionAdjunto
    /// </summary>
    public partial class sgcAccionAdjunto
    {
        public sgcAccionAdjunto()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigoDelAdjunto;
        public string CodigoDelAdjunto
        {
            get { return _codigoDelAdjunto; }
            set { _codigoDelAdjunto = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private bool _hallazgoAnalisis;
        public bool HallazgoAnalisis
        {
            get { return _hallazgoAnalisis; }
            set { _hallazgoAnalisis = value; }
        }

        private string _adjunto;
        public string Adjunto
        {
            get { return _adjunto; }
            set { _adjunto = value; }
        }

        private int _idAccion;
        public int IdAccion
        {
            get { return _idAccion; }
            set { _idAccion = value; }
        }

        #endregion
    }
}