using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proMateriaPrima
    /// </summary>
    public partial class proMateriaPrima
    {
        public proMateriaPrima()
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

        private string _codigoMateriaPrima;
        public string CodigoMateriaPrima
        {
            get { return _codigoMateriaPrima; }
            set { _codigoMateriaPrima = value; }
        }

        private DateTime? _fechaCreacion;
        public DateTime? FechaCreacion
        {
            get { return _fechaCreacion; }
            set { _fechaCreacion = value; }
        }

        private DateTime? _fechaModificacion;
        public DateTime? FechaModificacion
        {
            get { return _fechaModificacion; }
            set { _fechaModificacion = value; }
        }

        private string _usuario;
        public string Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
        }

        #endregion
    }
}