using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proPresentacion
    /// </summary>
    public partial class proPresentacion
    {
        public proPresentacion()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigoDePresentacion;
        public string CodigoDePresentacion
        {
            get { return _codigoDePresentacion; }
            set { _codigoDePresentacion = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private int _idProducto;
        public int IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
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