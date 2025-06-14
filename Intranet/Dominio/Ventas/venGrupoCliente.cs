namespace Dominio.Ventas
{
    /// <summary>
    /// Descripción breve de GrupoCliente
    /// </summary>
    public partial class venGrupoCliente
    {
        public venGrupoCliente()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _codiGcli;
        public string CodiGcli
        {
            get { return _codiGcli; }
            set { _codiGcli = value; }
        }

        private string _grupClie;
        public string GrupClie
        {
            get { return _grupClie; }
            set { _grupClie = value; }
        }

        #endregion
    }
}