using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proCategoria
    /// </summary>
    public partial class proCategoria
    {
        public proCategoria()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public proCategoria(int pId, string pCodigoCategoria, string pDescripcion)
        {
            _id = pId;
            _codigoCategoria = pCodigoCategoria;
            _descripcion = pDescripcion;
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigoCategoria;
        public string CodigoCategoria
        {
            get { return _codigoCategoria; }
            set { _codigoCategoria = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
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

        #endregion
    }
}