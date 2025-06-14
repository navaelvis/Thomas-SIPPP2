using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comProveedor
    /// </summary>
    public partial class comProveedor
    {
        public comProveedor()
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

        private string _nombreProveedor;
        public string NombreProveedor
        {
            get { return _nombreProveedor; }
            set { _nombreProveedor = value; }
        }

        private string _razonSocial;
        public string RazonSocial
        {
            get { return _razonSocial; }
            set { _razonSocial = value; }
        }

        private string _direccion;
        public string Direccion
        {
            get { return _direccion; }
            set { _direccion = value; }
        }

        private string _telefonos;
        public string Telefonos
        {
            get { return _telefonos; }
            set { _telefonos = value; }
        }

        private string _faxs;
        public string Faxs
        {
            get { return _faxs; }
            set { _faxs = value; }
        }

        private string _sitioWeb;
        public string SitioWeb
        {
            get { return _sitioWeb; }
            set { _sitioWeb = value; }
        }

        private string _rif;
        public string Rif
        {
            get { return _rif; }
            set { _rif = value; }
        }

        private string _nit;
        public string Nit
        {
            get { return _nit; }
            set { _nit = value; }
        }

        private bool _activo;
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; }
        }

        private bool _critico;
        public bool Critico
        {
            get { return _critico; }
            set { _critico = value; }
        }

        private DateTime? _fechaIngreso;
        public DateTime? FechaIngreso
        {
            get { return _fechaIngreso; }
            set { _fechaIngreso = value; }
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