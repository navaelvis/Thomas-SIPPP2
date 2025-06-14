using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invProductoCartonBolsa
    /// </summary>
    public partial class invProductoCartonBolsa
    {
        public invProductoCartonBolsa()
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

        private int _idProducto;
        public int  IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private int _idCarton;
        public int IdCarton
        {
            get { return _idCarton; }
            set { _idCarton = value; }
        }

        private int _idBolsa;
        public int IdBolsa
        {
            get { return _idBolsa; }
            set { _idBolsa = value; }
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