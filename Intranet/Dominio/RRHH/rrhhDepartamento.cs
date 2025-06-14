using System;

namespace Dominio.RRHH
{
    /// <summary>
    /// Descripción breve de Departamento
    /// </summary>
    public partial class rrhhDepartamento
    {
        public rrhhDepartamento()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public rrhhDepartamento(int pId, string pDepartamento)
        {
            _id = pId;
            _nombre = pDepartamento;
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

        private bool _activo;
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; }
        }

        private string _usuario;
        public string Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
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