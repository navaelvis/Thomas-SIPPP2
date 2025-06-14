using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comContacto
    /// </summary>
    public partial class comContacto
    {
        public comContacto()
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

        private string _nombreContacto;
        public string NombreContacto
        {
            get { return _nombreContacto; }
            set { _nombreContacto = value; }
        }

        private string _cargo;
        public string Cargo
        {
            get { return _cargo; }
            set { _cargo = value; }
        }

        private string _telefonos;
        public string Telefonos
        {
            get { return _telefonos; }
            set { _telefonos = value; }
        }

        private string _ext;
        public string Ext
        {
            get { return _ext; }
            set { _ext = value; }
        }

        private string _correoElectronico;
        public string CorreoElectronico
        {
            get { return _correoElectronico; }
            set { _correoElectronico = value; }
        }

        private string _cedula;
        public string Cedula
        {
            get { return _cedula; }
            set { _cedula = value; }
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