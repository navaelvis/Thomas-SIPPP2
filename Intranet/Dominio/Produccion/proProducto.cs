using System;

namespace Dominio.Produccion
{
    /// <summary>
    /// Descripción breve de Produccion
    /// </summary>
    public partial class proProducto
    {
        public proProducto()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        public proProducto(int pId, string pCodigoProducto, string pDescripcion, string pDescripcionLarga, double pPesoRef, string pCodigoVentor)
        {
            _id = pId;
            _codigoProducto = pCodigoProducto;
            _descripcion = pDescripcion;
            _descripcionLarga = pDescripcionLarga;
            _codigoVentor = pCodigoVentor;
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigoProducto;
        public string CodigoProducto
        {
            get { return _codigoProducto; }
            set { _codigoProducto = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private string _descripcionLarga;
        public string DescripcionLarga
        {
            get { return _descripcionLarga; }
            set { _descripcionLarga = value; }
        }

        private string _codigoVentor;
        public string CodigoVentor
        {
            get { return _codigoVentor; }
            set { _codigoVentor = value; }
        }

        private string _codigoSAP;
        public string CodigoSAP
        {
            get { return _codigoSAP; }
            set { _codigoSAP = value; }
        }

        private int? _idCategoria;
        public int? IdCategoria
        {
            get { return _idCategoria; }
            set { _idCategoria = value; }
        }

        private int? _idGrupoMateriaPrima;
        public int? IdGrupoMateriaPrima
        {
            get { return _idGrupoMateriaPrima; }
            set { _idGrupoMateriaPrima = value; }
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
        #endregion
    }
}