using System;

namespace Dominio.Compras
{
    /// <summary>
    /// Descripción breve de comOrdenCompra
    /// </summary>
    public partial class comOrdenCompra
    {
        public comOrdenCompra()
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
            set
            { 
                _id = value;
                //_numeroOrdenCompra = "00000".Substring(0, 5 - _id.ToString().Length) + _id.ToString();
            }
        }

        private string _codigoOrdenCompra;
        public string CodigoOrdenCompra
        {
            get { return _codigoOrdenCompra; }
            set { _codigoOrdenCompra = value; }
        }

        private int _idProveedor;
        public int IdProveedor
        {
            get { return _idProveedor; }
            set { _idProveedor = value; }
        }
        
        private string _numeroOrdenCompra;
        public string NumeroOrdenCompra
        {
            get { return _numeroOrdenCompra; }
            set { _numeroOrdenCompra = value; }
        }

        private DateTime _fecha;
        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        private string _solicitante;
        public string Solictante
        {
            get { return _solicitante; }
            set { _solicitante = value; }
        }

        private bool _cerrada;
        public bool Cerrada
        {
            get { return _cerrada; }
            set { _cerrada = value; }
        }

        private bool _aprobada;
        public bool Aprobada
        {
            get { return _aprobada; }
            set { _aprobada = value; }
        }

        private bool _aprobacionTecnica;
        public bool AprobacionTecnica
        {
            get { return _aprobacionTecnica; }
            set { _aprobacionTecnica = value; }
        }

        private bool _impresa;
        public bool Impresa
        {
            get { return _impresa; }
            set { _impresa = value; }
        }

        private int _idCondicionPago;
        public int IdCondicionPago
        {
            get { return _idCondicionPago; }
            set { _idCondicionPago = value; }
        }

        private int? _idGrupoProveedor;
        public int? IdGrupoProveedor
        {
            get { return _idGrupoProveedor; }
            set { _idGrupoProveedor = value; }
        }

        private bool _completa;
        public bool Completa
        {
            get { return _completa; }
            set { _completa = value; }
        }

        private bool _cancelada;
        public bool Cancelada
        {
            get { return _cancelada; }
            set { _cancelada = value; }
        }

        private string _canceladaPor;
        public string CanceladaPor
        {
            get { return _canceladaPor; }
            set { _canceladaPor = value; }
        }

        private string _motivoParaCancelar;
        public string MotivoParaCancelar
        {
            get { return _motivoParaCancelar; }
            set { _motivoParaCancelar = value; }
        }

        private int? _idRequisicion;
        public int? IdRequisicion
        {
            get { return _idRequisicion; }
            set { _idRequisicion = value; }
        }

        private decimal? tasaDeCambio;
        public decimal? TasaDeCambio
        {
            get { return tasaDeCambio; }
            set { tasaDeCambio = value; }
        }

        private string _numeroDeCotizacion;
        public string NumeroDeCotizacion
        {
            get { return _numeroDeCotizacion; }
            set { _numeroDeCotizacion = value; }
        }

        private DateTime _fechaCreada;
        public DateTime FechaCreada
        {
            get { return _fechaCreada; }
            set { _fechaCreada = value; }
        }

        private DateTime? _fechaAprobada;
        public DateTime? FechaAprobada
        {
            get { return _fechaAprobada; }
            set { _fechaAprobada = value; }
        }

        private DateTime? _fechaRecibida;
        public DateTime? FechaRecibida
        {
            get { return _fechaRecibida; }
            set { _fechaRecibida = value; }
        }

        private DateTime? _fechaCerrada;
        public DateTime? FechaCerrada
        {
            get { return _fechaCerrada; }
            set { _fechaCerrada = value; }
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

        private string _observacion;
        public string Observacion
        {
            get { return _observacion; }
            set { _observacion = value; }
        }

        private int _correlativo;
        public int Correlativo
        {
            get { return _correlativo; }
            set
            {
                if (value <= 0)
                    throw new Exception("El correlativo de compra no puede ser menor o igual a cero.");
                else
                    _correlativo = value;
            }
        }

        private string _aprobadoPor;
        public string AprobadoPor
        {
            get { return _aprobadoPor; }
            set { _aprobadoPor = value; }
        }

        private string _aprobacionTecnicaPor;
        public string AprobacionTecnicaPor
        {
            get { return _aprobacionTecnicaPor; }
            set { _aprobacionTecnicaPor = value; }
        }

        private string _cerradoPor;
        public string CerradoPor
        {
            get { return _cerradoPor; }
            set { _cerradoPor = value; }
        }
        #endregion
    }
}