using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invArticuloTipoMateriaPrima
    /// </summary>
    public partial class invArticuloTipoMateriaPrima
    {
        public invArticuloTipoMateriaPrima()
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

        private int _idArticulo;
        public int  IdArticulo
        {
            get { return _idArticulo; }
            set { _idArticulo = value; }
        }

        private int _idTipoMateriaPrima;
        public int IdTipoMateriaPrima
        {
            get { return _idTipoMateriaPrima; }
            set { _idTipoMateriaPrima = value; }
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