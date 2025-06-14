using System;

namespace Dominio.SGC
{
    /// <summary>
    /// Descripción breve de sgcProceso
    /// </summary>
    public partial class sgcProceso
    {
        public sgcProceso()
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

        private string _codigoProceso;
        public string CodigoProceso
        {
            get { return _codigoProceso; }
            set { _codigoProceso = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private int _ordenEnSGC;
        public int OrdenEnSGC
        {
            get { return _ordenEnSGC; }
            set { _ordenEnSGC = value; }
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

        private string _abreviado;
        public string Abreviado
        {
            get { return _abreviado; }
            set { _abreviado = value; }
        }

        #endregion
    }
}