using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invAlmacen
    /// </summary>
    public partial class invExistenciaBolsaCarton
    {
        public invExistenciaBolsaCarton()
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

        private string _ubicacion;
        public string Ubicacion
        {
            get { return _ubicacion; }
            set { _ubicacion = value; }
        }

        private int _idArticulo;
        public int IdArticulo
        {
            get { return _idArticulo; }
            set { _idArticulo = value; }
        }

        private bool _completa;
        public bool Completa
        {
            get { return _completa; }
            set { _completa = value; }
        }

        private decimal _cantidad;
        public decimal Cantidad
        {
            get { return _cantidad; }
            set { _cantidad = value; }
        }

        private string _numeroDeLote;
        public string NumeroDeLote
        {
            get { return _numeroDeLote; }
            set { _numeroDeLote = value; }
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