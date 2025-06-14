using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proTipoEmpaque
    /// </summary>
    public partial class proTipoEmpaque
    {
        public proTipoEmpaque()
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

        private string _material;
        public string Material
        {
            get { return _material; }
            set { _material = value; }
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