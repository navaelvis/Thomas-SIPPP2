using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de proGrupoMateriaPrima
    /// </summary>
    public partial class proGrupoMateriaPrima
    {
        public proGrupoMateriaPrima()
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

        private string _codigoGrupoMateriaPrima;
        public string CodigoGrupoMateriaPrima
        {
            get { return _codigoGrupoMateriaPrima; }
            set { _codigoGrupoMateriaPrima = value; }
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

        private string _usuario;
        public string Usuario
        {
            get { return _usuario; }
            set { _usuario = value; }
        }

        #endregion
    }
}