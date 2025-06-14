using System;

namespace Dominio.RRHH
{
    public partial class rrhhRangoDeEvaluacion
    {
        public rrhhRangoDeEvaluacion()
        {
        }

        #region Campos
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _codigoDeRango;
        public string CodigoDeRango
        {
            get { return _codigoDeRango; }
            set { _codigoDeRango = value; }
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

        private bool _activo;
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; }
        }

        private decimal _limiteInferior;
        public decimal LimiteInferior
        {
            get { return _limiteInferior; }
            set { _limiteInferior = value; }
        }

        private decimal _limiteSuperior;
        public decimal LimiteSuperior
        {
            get { return _limiteSuperior; }
            set { _limiteSuperior = value; }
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

        #region Propiedades públicas
        public bool EsValido
        {
            get { return _codigoDeRango != "" && _limiteInferior != 0 && _limiteSuperior != 0; }
        }
        #endregion
    }
}
