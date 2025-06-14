using System;

namespace Dominio.Inventario
{
    /// <summary>
    /// Descripción breve de invTipoMateriaPrima
    /// </summary>
    public partial class invTipoMateriaPrima
    {
        public invTipoMateriaPrima()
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

        private string _codigoTipoMateriaPrima;
        public string CodigoTipoMateriaPrima
        {
            get { return _codigoTipoMateriaPrima; }
            set { _codigoTipoMateriaPrima = value; }
        }

        private string _descripcion;
        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        private string _caracteristicasDelEmpaque;
        public string CaracteristicasDelEmpaque
        {
            get { return _caracteristicasDelEmpaque; }
            set { _caracteristicasDelEmpaque = value; }
        }

        private int _sacosPorEstiba;
        public int SacosPorEstiba
        {
            get { return _sacosPorEstiba; }
            set { _sacosPorEstiba = value; }
        }

        private decimal _pesoPorSaco;
        public decimal PesoPorSaco
        {
            get { return _pesoPorSaco; }
            set { _pesoPorSaco = value; }
        }

        private decimal _pesoPorEstiba;
        public decimal PesoPorEstiba
        {
            get { return _pesoPorEstiba; }
            set { _pesoPorEstiba = value; }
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