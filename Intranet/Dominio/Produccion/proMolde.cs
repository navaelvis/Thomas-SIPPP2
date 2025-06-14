using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proMolde
    /// </summary>
    public partial class proMolde
    {
        public proMolde()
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

        private string _nombre;
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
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

        private int? _cavidades;
        public int? Cavidades
        {
            get { return _cavidades; }
            set { _cavidades = value; }
        }

        private int? _idProducto;
        public int? IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        #endregion
    }
}