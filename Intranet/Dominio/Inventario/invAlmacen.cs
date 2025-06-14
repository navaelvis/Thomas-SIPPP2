using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invAlmacen
    /// </summary>
    public partial class invAlmacen
    {
        public invAlmacen()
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

        private string _codigoAlmacen;
        public string CodigoAlmacen
        {
            get { return _codigoAlmacen; }
            set { _codigoAlmacen = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private int? _idTipoAlmacen;
        public int? IdTipoAlmacen
        {
            get { return _idTipoAlmacen; }
            set { _idTipoAlmacen = value; }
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