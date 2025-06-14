using System;

namespace Dominio.SHA
{
    /// <summary>
    /// Descripción breve de shaAreaImpacto
    /// </summary>
    public partial class shaAreaImpacto
    {
        public shaAreaImpacto()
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

        private string _codigoAreaImpacto;
        public string CodigoAreaImpacto
        {
            get { return _codigoAreaImpacto; }
            set { _codigoAreaImpacto = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private string _abreviado;
        public string Abreviado
        {
            get { return _abreviado; }
            set { _abreviado = value; }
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

        private bool _activa;
        public bool Activa
        {
            get { return _activa; }
            set { _activa = value; }
        }

        #endregion
    }
}