using System;

namespace Dominio.General
{
    /// <summary>
    /// Descripción breve de genUsuario
    /// </summary>
    public partial class genUsuario
    {
        public genUsuario()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }

        #region Campos
        private string _userName = "";
        public string UserName
        {
            get { return _userName; }
            set { _userName = value; }
        }

        private string _nombre;
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        private string _email;
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        #region Administración
        private string _admBanco;
        public string AdmBanco
        {
            get { return _admBanco; }
            set { _admBanco = value; }
        }

        private string _admDisponibilidad;
        public string AdmDisponibilidad
        {
            get { return _admDisponibilidad; }
            set { _admDisponibilidad = value; }
        }
        #endregion
        #region Producción
        private string _proArticuloPlanta;
        public string ProArticuloPlanta
        {
            get { return _proArticuloPlanta; }
            set { _proArticuloPlanta = value; }
        }

        private string _proCausaParada = "";
        public string ProCausaParada
        {
            get { return _proCausaParada; }
            set { _proCausaParada = value; }
        }

        private string _proTipoAusencia;
        public string ProTipoAusencia
        {
            get { return _proTipoAusencia; }
            set { _proTipoAusencia = value; }
        }

        private string _proGrupoCausaParada = "";
        public string ProGrupoCausaParada
        {
            get { return _proGrupoCausaParada; }
            set { _proGrupoCausaParada = value; }
        }

        private string _proLaminadora = "";
        public string ProLaminadora
        {
            get { return _proLaminadora; }
            set { _proLaminadora = value; }
        }

        private string _proMaquina = "";
        public string ProMaquina
        {
            get { return _proMaquina; }
            set { _proMaquina = value; }
        }

        private string _proMolde = "";
        public string ProMolde
        {
            get { return _proMolde; }
            set { _proMolde = value; }
        }

        private string _proPlanta = "";
        public string ProPlanta
        {
            get { return _proPlanta; }
            set { _proPlanta = value; }
        }

        private string _proRoles = "";
        public string ProRoles
        {
            get { return _proRoles; }
            set { _proRoles = value; }
        }

        private string _proTurno = "";
        public string ProTurno
        {
            get { return _proTurno; }
            set { _proTurno = value; }
        }

        private string _proCategoria = "";
        public string ProCategoria
        {
            get { return _proCategoria; }
            set { _proCategoria = value; }
        }

        private string _proProducto = "";
        public string ProProducto
        {
            get { return _proProducto; }
            set { _proProducto = value; }
        }

        private string _proTipoEmpaque = "";
        public string ProTipoEmpaque
        {
            get { return _proTipoEmpaque; }
            set { _proTipoEmpaque = value; }
        }

        private string _produccionPS;
        public string ProduccionPS
        {
            get { return _produccionPS; }
            set { _produccionPS = value; }
        }

        private string _programaPS;
        public string ProgramaPS
        {
            get { return _programaPS; }
            set { _programaPS = value; }
        }

        private string _consultaPS;
        public string ConsultaPS
        {
            get { return _consultaPS; }
            set { _consultaPS = value; }
        }

        private string _reportesPS;
        public string ReportesPS
        {
            get { return _reportesPS; }
            set { _reportesPS = value; }
        }

        private string _produccionPP;
        public string ProduccionPP
        {
            get { return _produccionPP; }
            set { _produccionPP = value; }
        }

        private string _programaPP;
        public string ProgramaPP
        {
            get { return _programaPP; }
            set { _programaPP = value; }
        }

        private string _consultaPP;
        public string ConsultaPP
        {
            get { return _consultaPP; }
            set { _consultaPP = value; }
        }

        private string _reportesPP;
        public string ReportesPP
        {
            get { return _reportesPP; }
            set { _reportesPP = value; }
        }

        private string _produccionPP2;
        public string ProduccionPP2
        {
            get { return _produccionPP2; }
            set { _produccionPP2 = value; }
        }

        private string _programaPP2;
        public string ProgramaPP2
        {
            get { return _programaPP2; }
            set { _programaPP2 = value; }
        }

        private string _consultaPP2;
        public string ConsultaPP2
        {
            get { return _consultaPP2; }
            set { _consultaPP2 = value; }
        }

        private string _reportesPP2;
        public string ReportesPP2
        {
            get { return _reportesPP2; }
            set { _reportesPP2 = value; }
        }

        private string _laminacionPS;
        public string LaminacionPS
        {
            get { return _laminacionPS; }
            set { _laminacionPS = value; }
        }

        private string _laminacionPP;
        public string LaminacionPP
        {
            get { return _laminacionPP; }
            set { _laminacionPP = value; }
        }

        private string _ausenciasPS;
        public string AusenciasPS
        {
            get { return _ausenciasPS; }
            set { _ausenciasPS = value; }
        }

        private string _ausenciasPP;
        public string AusenciasPP
        {
            get { return _ausenciasPP; }
            set { _ausenciasPP = value; }
        }

        private string _ausenciasPP2;
        public string AusenciasPP2
        {
            get { return _ausenciasPP2; }
            set { _ausenciasPP2 = value; }
        }

        private string _proMateriaPrima;
        public string ProMateriaPrima
        {
            get { return _proMateriaPrima; }
            set { _proMateriaPrima = value; }
        }

        private string _tableroIndicadores;
        public string TableroIndicadores
        {
            get { return _tableroIndicadores; }
            set { _tableroIndicadores = value; }
        }
        #endregion
        #region Operaciones
        private string _opeAprobarProgramaDeProduccion;
        public string OpeAprobarProgramaDeProduccion
        {
            get { return _opeAprobarProgramaDeProduccion; }
            set { _opeAprobarProgramaDeProduccion = value; }
        }

        private string _opeExistenciaInventario;
        public string OpeExistenciaInventario
        {
            get { return _opeExistenciaInventario; }
            set { _opeExistenciaInventario = value; }
        }
        #endregion
        #region Ventas
        private string _mttoCuotas;
        public string MttoCuotas
        {
            get { return _mttoCuotas; }
            set { _mttoCuotas = value; }
        }

        private string _resultadosRutas;
        public string ResultadosRutas
        {
            get { return _resultadosRutas; }
            set { _resultadosRutas = value; }
        }

        private string _efectividadOperaciones;
        public string EfectividadOperaciones
        {
            get { return _efectividadOperaciones; }
            set { _efectividadOperaciones = value; }
        }

        private string _venCuotas;
        public string VenCuotas
        {
            get { return _venCuotas; }
            set { _venCuotas = value; }
        }

        private string _venAvisoDeCobro;
        public string VenAvisoDeCobro
        {
            get { return _venAvisoDeCobro; }
            set { _venAvisoDeCobro = value; }
        }

        private string _venCobranza;
        public string VenCobranza
        {
            get { return _venCobranza; }
            set { _venCobranza = value; }
        }

        private string _venUsuarioRuta;
        public string VenUsuarioRuta
        {
            get { return _venUsuarioRuta; }
            set { _venUsuarioRuta = value; }
        }

        private string _venAspecto;
        public string VenAspecto
        {
            get { return _venAspecto; }
            set { _venAspecto = value; }
        }

        private string _venEvaluacionClienteTransportista;
        public string VenEvaluacionClienteTransportista
        {
            get { return _venEvaluacionClienteTransportista; }
            set { _venEvaluacionClienteTransportista = value; }
        }

        private string _venTransporte;
        public string VenTrasnporte
        {
            get { return _venTransporte; }
            set { _venTransporte = value; }
        }

        #endregion
        #region Compras
        private string _comProveedor;
        public string ComProveedor
        {
            get { return _comProveedor; }
            set { _comProveedor = value; }
        }

        private string _comTipoProveedor;
        public string ComTipoProveedor
        {
            get { return _comTipoProveedor; }
            set { _comTipoProveedor = value; }
        }

        private string _comOrdenCompra;
        public string ComOrdenCompra
        {
            get { return _comOrdenCompra; }
            set { _comOrdenCompra = value; }
        }

        private string _comAprobarOrdenCompra;
        public string ComAprobarOrdenCompra
        {
            get { return _comAprobarOrdenCompra; }
            set { _comAprobarOrdenCompra = value; }
        }

        private string _comCondicionPago;
        public string ComCondicionPago
        {
            get { return _comCondicionPago; }
            set { _comCondicionPago = value; }
        }

        private string _comRecepcion;
        public string ComRecepcion
        {
            get { return _comRecepcion; }
            set { _comRecepcion = value; }
        }

        private string _comRequisito;
        public string ComRequisito
        {
            get { return _comRequisito; }
            set { _comRequisito = value; }
        }

        private string _comEvaluaciones;
        public string ComEvaluaciones
        {
            get { return _comEvaluaciones; }
            set { _comEvaluaciones = value; }
        }

        private string _comGrupoProveedor;
        public string ComGrupoProveedor
        {
            get { return _comGrupoProveedor; }
            set { _comGrupoProveedor = value; }
        }

        private string _comEliminarOrdenCompra;
        public string ComEliminarOrdenCompra
        {
            get { return _comEliminarOrdenCompra; }
            set { _comEliminarOrdenCompra = value; }
        }

        private string _comAspecto;
        public string ComAspecto
        {
            get { return _comAspecto; }
            set { _comAspecto = value; }
        }

        private string _comHistoricoDeEvaluacion;
        public string ComHistoricoDeEvaluacion
        {
            get { return _comHistoricoDeEvaluacion; }
            set { _comHistoricoDeEvaluacion = value; }
        }

        private string _comReporte;
        public string ComReporte
        {
            get { return _comReporte; }
            set { _comReporte = value; }
        }

        private string _comRequisicionDeCompra;
        public string ComRequisicionDeCompra
        {
            get { return _comRequisicionDeCompra; }
            set { _comRequisicionDeCompra = value; }
        }

        private string _comAprobarRequisicionDeCompra;
        public string ComAprobarRequisicionDeCompra
        {
            get { return _comAprobarRequisicionDeCompra; }
            set { _comAprobarRequisicionDeCompra = value; }
        }

        private string _comPrioridadRequisicionDeCompra;
        public string ComPrioridadRequisicionDeCompra
        {
            get { return _comPrioridadRequisicionDeCompra; }
            set { _comPrioridadRequisicionDeCompra = value; }
        }

        #endregion
        #region Inventario
        private string _invArticulo;
        public string InvArticulo
        {
            get { return _invArticulo; }
            set { _invArticulo = value; }
        }

        private string _invUnidadMedida;
        public string InvUnidadMedida
        {
            get { return _invUnidadMedida; }
            set { _invUnidadMedida = value; }
        }

        private string _invAlmacen;
        public string InvAlmacen
        {
            get { return _invAlmacen; }
            set { _invAlmacen = value; }
        }

        private string _invTipoAlmacen;
        public string InvTipoAlmacen
        {
            get { return _invTipoAlmacen; }
            set { _invTipoAlmacen = value; }
        }

        private string _invMovimiento;
        public string InvMovimiento
        {
            get { return _invMovimiento; }
            set { _invMovimiento = value; }
        }

        private string _invTipoMovimiento;
        public string InvTipoMovimiento
        {
            get { return _invTipoMovimiento; }
            set { _invTipoMovimiento = value; }
        }

        private string _invTransferencia;
        public string InvTransferencia
        {
            get { return _invTransferencia; }
            set { _invTransferencia = value; }
        }

        private string _invAjuste;
        public string InvAjuste
        {
            get { return _invAjuste; }
            set { _invAjuste = value; }
        }

        private string _invAprobarAjuste;
        public string InvAprobarAjuste
        {
            get { return _invAprobarAjuste; }
            set { _invAprobarAjuste = value; }
        }

        private string _invProductoCartonBolsa;
        public string InvProductoCartonBolsa
        {
            get { return _invProductoCartonBolsa; }
            set { _invProductoCartonBolsa = value; }
        }

        private string _invRequisicion;
        public string InvRequisicion
        {
            get { return _invRequisicion; }
            set { _invRequisicion = value; }
        }

        private string _invArticuloTipoMateriaPrima;
        public string InvArticuloTipoMateriaPrima
        {
            get { return _invArticuloTipoMateriaPrima; }
            set { _invArticuloTipoMateriaPrima = value; }
        }

        private string _invExistencia;
        public string InvExistencia
        {
            get { return _invExistencia; }
            set { _invExistencia = value; }
        }

        private string _invMateriaPrimaRequisicion;
        public string InvMateriaPrimaRequisicion
        {
            get { return _invMateriaPrimaRequisicion; }
            set { _invMateriaPrimaRequisicion = value; }
        }

        private string _invMateriaPrimaDevolucion;
        public string InvMateriaPrimaDevolucion
        {
            get { return _invMateriaPrimaDevolucion; }
            set { _invMateriaPrimaDevolucion = value; }
        }

        private string _invMateriaPrimaExistencia;
        public string InvMateriaPrimaExistencia
        {
            get { return _invMateriaPrimaExistencia; }
            set { _invMateriaPrimaExistencia = value; }
        }

        private string _invMateriaPrimaTraslados;
        public string InvMateriaPrimaTraslados
        {
            get { return _invMateriaPrimaTraslados; }
            set { _invMateriaPrimaTraslados = value; }
        }

        private string _invMateriaPrimaRecepcion;
        public string InvMateriaPrimaRecepcion
        {
            get { return _invMateriaPrimaRecepcion; }
            set { _invMateriaPrimaRecepcion = value; }
        }

        private string _invProductoTerminadoEstructura;
        public string InvProductoTerminadoEstructura
        {
            get { return _invProductoTerminadoEstructura; }
            set { _invProductoTerminadoEstructura = value; }
        }

        private string _invProductoTerminadoMovimiento;
        public string InvProductoTerminadoMovimiento
        {
            get { return _invProductoTerminadoMovimiento; }
            set { _invProductoTerminadoMovimiento = value; }
        }

        private string _invProductoTerminadoExistencia;
        public string InvProductoTerminadoExistencia
        {
            get { return _invProductoTerminadoExistencia; }
            set { _invProductoTerminadoExistencia = value; }
        }

        private string _invAprobarTransferencia;
        public string InvAprobarTransferencia
        {
            get { return _invAprobarTransferencia; }
            set { _invAprobarTransferencia = value; }
        }
        #endregion
        #region SGC
        private string _sgc;
        public string SGC
        {
            get { return _sgc; }
            set { _sgc = value; }
        }

        private string _sgcTipoAccion;
        public string SgcTipoAccion
        {
            get { return _sgcTipoAccion; }
            set { _sgcTipoAccion = value; }
        }

        private string _sgcEstadoAccion;
        public string SgcEstadoAccion
        {
            get { return _sgcEstadoAccion; }
            set { _sgcEstadoAccion = value; }
        }

        private string _sgcViaDeteccion;
        public string SgcViaDeteccion
        {
            get { return _sgcViaDeteccion; }
            set { _sgcViaDeteccion = value; }
        }

        private string _sgcProceso;
        public string SgcProceso
        {
            get { return _sgcProceso; }
            set { _sgcProceso = value; }
        }

        private string _sgcAreaImpacto;
        public string SgcAreaImpacto
        {
            get { return _sgcAreaImpacto; }
            set { _sgcAreaImpacto = value; }
        }

        private string _sgcAccion;
        public string SgcAccion
        {
            get { return _sgcAccion; }
            set { _sgcAccion = value; }
        }

        private string _sgcSeguimientoAccion;
        public string SgcSeguimientoAccion
        {
            get { return _sgcSeguimientoAccion; }
            set { _sgcSeguimientoAccion = value; }
        }

        private string _sgcCerrarAccion;
        public string SgcCerrarAccion
        {
            get { return _sgcCerrarAccion; }
            set { _sgcCerrarAccion = value; }
        }

        private string _sgcUsuarioProceso;
        public string SgcUsuarioProceso
        {
            get { return _sgcUsuarioProceso; }
            set { _sgcUsuarioProceso = value; }
        }

        private string _sgcAvanceAccion;
        public string SgcAvanceAccion
        {
            get { return _sgcAvanceAccion; }
            set { _sgcAvanceAccion = value; }
        }

        private string _sgcTipoProductoNoConforme;
        public string SgcTipoProductoNoConforme
        {
            get { return _sgcTipoProductoNoConforme; }
            set { _sgcTipoProductoNoConforme = value; }
        }

        private string _sgcAtributosDeCalidad;
        public string SgcAtributosDeCalidad
        {
            get { return _sgcAtributosDeCalidad; }
            set { _sgcAtributosDeCalidad = value; }
        }

        private string _sgcAnalisisDeAtributos;
        public string SgcAnalisisDeAtributos
        {
            get { return _sgcAnalisisDeAtributos; }
            set { _sgcAnalisisDeAtributos = value; }
        }

        private string _sgcAccionesParaComite;
        public string SgcAccionesParaComite
        {
            get { return _sgcAccionesParaComite; }
            set { _sgcAccionesParaComite = value; }
        }

        private string _sgcIndicador;
        public string SgcIndicador
        {
            get { return _sgcIndicador; }
            set { _sgcIndicador = value; }
        }

        #endregion
        #region Mantenimiento
        private string _manAusencias;
        public string ManAusencias
        {
            get { return _manAusencias; }
            set { _manAusencias = value; }
        }

        #endregion
        #region RRHH
        private string _rrhhAusencia;
        public string RRHHAusencia
        {
            get { return _rrhhAusencia; }
            set { _rrhhAusencia = value; }
        }

        private string _rrhhReporte;
        public string RRHHReporte
        {
            get { return _rrhhReporte; }
            set { _rrhhReporte = value; }
        }

        private string _rrhhTrabajador;
        public string RRHHTrabajador
        {
            get { return _rrhhTrabajador; }
            set { _rrhhTrabajador = value; }
        }

        private string _rrhhNivel;
        public string RRHHNivel
        {
            get { return _rrhhNivel; }
            set { _rrhhNivel = value; }
        }

        private string _rrhhFactor;
        public string RRHHFactor
        {
            get { return _rrhhFactor; }
            set { _rrhhFactor = value; }
        }

        private string _rrhhPeriodo;
        public string RRHHPeriodo
        {
            get { return _rrhhPeriodo; }
            set { _rrhhPeriodo = value; }
        }

        private string _rrhhRango;
        public string RRHHRango
        {
            get { return _rrhhRango; }
            set { _rrhhRango = value; }
        }

        private string _rrhhEvaluacion;
        public string RRHHEvaluacion
        {
            get { return _rrhhEvaluacion; }
            set { _rrhhEvaluacion = value; }
        }

        private string _rrhhCargo;
        public string RRHHCargo
        {
            get { return _rrhhCargo; }
            set { _rrhhCargo = value; }
        }

        private string _rrhhAsignarHorario;
        public string RRHHAsignarHorario
        {
            get { return _rrhhAsignarHorario; }
            set { _rrhhAsignarHorario = value; }
        }

        private string _rrhhMatrizIdeal;
        public string RRHHMatrizIdeal
        {
            get { return _rrhhMatrizIdeal; }
            set { _rrhhMatrizIdeal = value; }
        }

        private string _rrhhHorasNocturnas;
        public string RRHHHorasNocturnas
        {
            get { return _rrhhHorasNocturnas; }
            set { _rrhhHorasNocturnas = value; }
        }

        private string _rrhhFormacion;
        public string RRHHFormacion
        {
            get { return _rrhhFormacion; }
            set { _rrhhFormacion = value; }
        }

        private string _rrhhFormacionConfiguracion;
        public string RRHHFormacionConfiguracion
        {
            get { return _rrhhFormacionConfiguracion; }
            set { _rrhhFormacionConfiguracion = value; }
        }

        #endregion
        #region Sistemas
        private string _sisSolicitud;
        public string SisSolicitud
        {
            get { return _sisSolicitud; }
            set { _sisSolicitud = value; }
        }

        private string _sisRevisionDeSolicitud;
        public string SisRevisionDeSolicitud
        {
            get { return _sisRevisionDeSolicitud; }
            set { _sisRevisionDeSolicitud = value; }
        }
        #endregion

        private bool _activo;
        public bool Activo
        {
            get { return _activo; }
            set { _activo = value; }
        }

        private DateTime _fechaCreacion;
        public DateTime FechaCreacion
        {
            get { return _fechaCreacion; }
            set { _fechaCreacion = value; }
        }

        private DateTime _fechaModificacion;
        public DateTime FechaModificacion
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