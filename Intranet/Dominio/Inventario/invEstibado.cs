using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invAlmacen
    /// </summary>
    public partial class invEstibado
    {
        public invEstibado()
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

        private string _codigoDeEstibado;
        public string CodigoDeEstibado
        {
            get { return _codigoDeEstibado; }
            set { _codigoDeEstibado = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private int _idProducto;
        public int IdProducto
        {
            get { return _idProducto; }
            set { _idProducto = value; }
        }

        private int? _idPresentacion;
        public int? IdPresentacion
        {
            get { return _idPresentacion; }
            set { _idPresentacion = value; }
        }

        private int _cajasPorEstiba;
        public int CajasPorEstiba
        {
            get { return _cajasPorEstiba; }
            set { _cajasPorEstiba = value; }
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