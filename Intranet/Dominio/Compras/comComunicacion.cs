using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comComunicacion
    /// </summary>
    public partial class comComunicacion
    {
        public comComunicacion()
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

        private int _idProveedor;
        public int IdProveedor
        {
            get { return _idProveedor; }
            set { _idProveedor = value; }
        }

        private string _archivo;
        public string Archivo
        {
            get { return _archivo; }
            set { _archivo = value; }
        }

        private string _observacion;
        public string Observacion
        {
            get { return _observacion; }
            set { _observacion = value; }
        }

        private string _codigoComunicacion;
        public string CodigoComunicacion
        {
            get { return _codigoComunicacion; }
            set { _codigoComunicacion = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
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