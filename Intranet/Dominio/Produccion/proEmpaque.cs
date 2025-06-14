using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proEmpaque
    /// </summary>
    public partial class proEmpaque
    {
        public proEmpaque()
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

        private int _idTipoEmpaque;
        public int IdTipoEmpaque
        {
            get { return _idTipoEmpaque; }
            set { _idTipoEmpaque = value; }
        }

        private double? _pesoRef;
        public double? PesoRef
        {
            get { return _pesoRef; }
            set { _pesoRef = value; }
        }

        private int _idProducto;
        public int IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private string _nombre;
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        private string _capacidad;
        public string Capacidad
        {
            get { return _capacidad; }
            set { _capacidad = value; }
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