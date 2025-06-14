using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proPlanta
    /// </summary>
    public partial class proPlanta
    {
        public proPlanta()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public proPlanta(int pId, string pNombre)
        {
            _id = pId;
            _nombre = pNombre;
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
        #endregion
    }    
}