using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invAlmacen
    /// </summary>
    public partial class invPasillo
    {
        public invPasillo()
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

        private string _codigoDePasillo;
        public string CodigoDePasillo
        {
            get { return _codigoDePasillo; }
            set { _codigoDePasillo = value; }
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

        private int? _idAlmacen;
        public int? IdAlmacen
        {
            get { return _idAlmacen; }
            set { _idAlmacen = value; }
        }

        private int _inicioY;
        public int InicioY
        {
            get { return _inicioY; }
            set { _inicioY = value; }
        }

        private int _inicioX;
        public int InicioX
        {
            get { return _inicioX; }
            set { _inicioX = value; }
        }

        private bool _izquierdaDerecha;
        public bool IzquierdaDerecha
        {
            get { return _izquierdaDerecha; }
            set { _izquierdaDerecha = value; }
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