using Dominio.General;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.General
{
    /// <summary>
    /// Descripción breve de MetodosUsuario
    /// </summary>
    public partial class MetodosUsuario
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(genUsuario pUsuario, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into genUsuario (UserName, email, nombre, fechaCreacion, ProCausaParada, ProGrupoCausaParada, ProLaminadora, ProMaquina, proArticuloPlanta, " +
                                                                               "ProMolde, ProPlanta, ProRoles, ProTurno, ProCategoria, ProProducto, ProTipoEmpaque, " +
                                                                               "produccionPS, programaPS, consultaPS, reportesPS, produccionPP, programaPP, consultaPP, reportesPP, " +
                                                                               "produccionPP2, programaPP2, consultaPP2, reportesPP2, mttoCuotas, resultadosRutas, efectividadOperaciones, " +
                                                                               "laminacionPS, laminacionPP, ProTipoAusencia, AusenciasPS, AusenciasPP, AusenciasPP2, TableroIndicadores, ProMateriaPrima, usuario, " +
                                                                               "venCuotas, venCobranza, venAvisoDeCobro, venUsuarioRuta, venAspecto, venEvaluacionClienteTransportista, venTransporte, " +
                                                                               "invAlmacen, invMovimiento, invTransferencia, invTipoAlmacen, invTipoMovimiento, invAjuste, invAprobarAjuste, " +
                                                                               "invProductoCartonBolsa, invRequisicion, invExistencia, invMateriaPrimaRequisicion, invMateriaPrimaDevolucion, invMateriaPrimaExistencia, invMateriaPrimaTraslados, invMateriaPrimaRecepcion, " +
                                                                               "InvProductoTerminadoEstructura, InvProductoTerminadoMovimiento, InvProductoTerminadoExistencia, " +
                                                                               "invAprobarTransferencia, invArticuloTipoMateriaPrima, " +
                                                                               "manAusencias, " +
                                                                               "opeExistenciaInventario, opeAprobarProgramaDeProduccion, " +
                                                                               "sisSolicitud, sisRevisionDeSolicitud, " +
                                                                               "sgc, sgcEstadoAccion, sgcTipoAccion, sgcProceso, sgcAreaImpacto, sgcViaDeteccion, sgcAccion, sgcSeguimientoAccion, sgcCerrarAccion, " +
                                                                               "sgcUsuarioProceso, sgcAvanceAccion, sgcTipoProductoNoConforme, sgcAtributosDeCalidad, sgcAnalisisDeAtributos, " +
                                                                               "sgcAccionesParaComite, sgcIndicador, " +
                                                                               "rrhhAusencia, rrhhReporte, rrhhTrabajador, RRHHNivel, RRHHFactor, RRHHPeriodo, RRHHRango, RRHHEvaluacion, " +
                                                                               "rrhhCargo, rrhhAsignarHorario, rrhhMatrizIdeal, rrhhHorasNocturnas, rrhhFormacion, rrhhFormacionConfiguracion, " +
                                                                               "comProveedor, comTipoProveedor, comGrupoProveedor, invArticulo, invUnidadMedida, comOrdenCompra, comAprobarOrdenCompra, comEliminarOrdenCompra, " +
                                                                               "comHistoricoDeEvaluacion, comReporte, comRequisicionDeCompra, ComAprobarRequisicionDeCompra, ComPrioridadRequisicionDeCompra, " +
                                                                               "comCondicionPago, comRecepcion, comEvaluaciones, comAspecto, comRequisito, " + 
                                                                               "admBanco, admDisponibilidad, " +
                                                                               "activo) " +
                                                       "values ('" + pUsuario.UserName + "', " +
                                                                "'" + pUsuario.Email + "', " +
                                                                "'" + pUsuario.Nombre + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pUsuario.ProCausaParada + "', " +
                                                                "'" + pUsuario.ProGrupoCausaParada + "', " +
                                                                "'" + pUsuario.ProLaminadora + "', " +
                                                                "'" + pUsuario.ProMaquina + "', " +
                                                                "'" + pUsuario.ProArticuloPlanta + "', " +
                                                                "'" + pUsuario.ProMolde + "', " +
                                                                "'" + pUsuario.ProPlanta + "', " +
                                                                "'" + pUsuario.ProRoles + "', " +
                                                                "'" + pUsuario.ProTurno + "', " +
                                                                "'" + pUsuario.ProCategoria + "', " +
                                                                "'" + pUsuario.ProProducto + "', " +
                                                                "'" + pUsuario.ProTipoEmpaque + "', " +
                                                                "'" + pUsuario.ProduccionPS + "', " +
                                                                "'" + pUsuario.ProgramaPS + "', " +
                                                                "'" + pUsuario.ConsultaPS + "', " +
                                                                "'" + pUsuario.ReportesPS + "', " +
                                                                "'" + pUsuario.ProduccionPP + "', " +
                                                                "'" + pUsuario.ProgramaPP + "', " +
                                                                "'" + pUsuario.ConsultaPP + "', " +
                                                                "'" + pUsuario.ReportesPP + "', " +
                                                                "'" + pUsuario.ProduccionPP2 + "', " +
                                                                "'" + pUsuario.ProgramaPP2 + "', " +
                                                                "'" + pUsuario.ConsultaPP2 + "', " +
                                                                "'" + pUsuario.ReportesPP2 + "', " +
                                                                "'" + pUsuario.MttoCuotas + "', " +
                                                                "'" + pUsuario.ResultadosRutas + "', " +
                                                                "'" + pUsuario.EfectividadOperaciones + "', " +
                                                                "'" + pUsuario.LaminacionPS + "'," +
                                                                "'" + pUsuario.LaminacionPP + "'," +
                                                                "'" + pUsuario.ProTipoAusencia + "', " +
                                                                "'" + pUsuario.AusenciasPS + "', " +
                                                                "'" + pUsuario.AusenciasPP + "', " +
                                                                "'" + pUsuario.AusenciasPP2 + "', " +
                                                                "'" + pUsuario.TableroIndicadores + "', " +
                                                                "'" + pUsuario.ProMateriaPrima + "', " +
                                                                "'" + pUsuario.Usuario + "', " +
                                                                "'" + pUsuario.VenCuotas + "', " +
                                                                "'" + pUsuario.VenCobranza + "', " +
                                                                "'" + pUsuario.VenAvisoDeCobro + "', " +
                                                                "'" + pUsuario.VenUsuarioRuta + "', " +
                                                                "'" + pUsuario.VenAspecto + "', " +
                                                                "'" + pUsuario.VenEvaluacionClienteTransportista + "', " +
                                                                "'" + pUsuario.VenTrasnporte + "', " +
                                                                "'" + pUsuario.InvAlmacen + "', " +
                                                                "'" + pUsuario.InvMovimiento + "', " +
                                                                "'" + pUsuario.InvTransferencia + "', " +
                                                                "'" + pUsuario.InvTipoAlmacen + "', " +
                                                                "'" + pUsuario.InvTipoMovimiento + "', " +
                                                                "'" + pUsuario.InvAjuste + "', " +
                                                                "'" + pUsuario.InvAprobarAjuste + "', " +
                                                                "'" + pUsuario.InvProductoCartonBolsa + "', " +
                                                                "'" + pUsuario.InvRequisicion + "', " +
                                                                "'" + pUsuario.InvExistencia + "', " +
                                                                "'" + pUsuario.InvMateriaPrimaRequisicion + "', " +
                                                                "'" + pUsuario.InvMateriaPrimaDevolucion + "', " +
                                                                "'" + pUsuario.InvMateriaPrimaExistencia + "', " +
                                                                "'" + pUsuario.InvMateriaPrimaTraslados + "', " +
                                                                "'" + pUsuario.InvMateriaPrimaRecepcion + "', " +
                                                                "'" + pUsuario.InvProductoTerminadoEstructura + "', " +
                                                                "'" + pUsuario.InvProductoTerminadoMovimiento + "', " +
                                                                "'" + pUsuario.InvProductoTerminadoExistencia + "', " +
                                                                "'" + pUsuario.InvAprobarTransferencia + "', " +
                                                                "'" + pUsuario.InvArticuloTipoMateriaPrima + "', " +
                                                                "'" + pUsuario.ManAusencias + "', " +
                                                                "'" + pUsuario.OpeExistenciaInventario + "', " +
                                                                "'" + pUsuario.OpeAprobarProgramaDeProduccion + "', " +
                                                                "'" + pUsuario.SisSolicitud + "', " +
                                                                "'" + pUsuario.SisRevisionDeSolicitud + "', " +
                                                                "'" + pUsuario.SGC + "', " +
                                                                "'" + pUsuario.SgcEstadoAccion + "', " +
                                                                "'" + pUsuario.SgcTipoAccion + "', " +
                                                                "'" + pUsuario.SgcProceso + "', " +
                                                                "'" + pUsuario.SgcAreaImpacto + "', " +
                                                                "'" + pUsuario.SgcViaDeteccion + "', " +
                                                                "'" + pUsuario.SgcAccion + "', " +
                                                                "'" + pUsuario.SgcSeguimientoAccion + "', " +
                                                                "'" + pUsuario.SgcCerrarAccion + "', " +
                                                                "'" + pUsuario.SgcUsuarioProceso + "', " +
                                                                "'" + pUsuario.SgcAvanceAccion + "', " +
                                                                "'" + pUsuario.SgcTipoProductoNoConforme + "', " +
                                                                "'" + pUsuario.SgcAtributosDeCalidad + "', " +
                                                                "'" + pUsuario.SgcAnalisisDeAtributos + "', " +
                                                                "'" + pUsuario.SgcAccionesParaComite + "', " +
                                                                "'" + pUsuario.SgcIndicador + "', " +
                                                                "'" + pUsuario.RRHHAusencia + "', " +
                                                                "'" + pUsuario.RRHHReporte + "', " +
                                                                "'" + pUsuario.RRHHTrabajador + "', " +
                                                                "'" + pUsuario.RRHHNivel + "', " +
                                                                "'" + pUsuario.RRHHFactor + "', " +
                                                                "'" + pUsuario.RRHHPeriodo + "', " +
                                                                "'" + pUsuario.RRHHRango + "', " +
                                                                "'" + pUsuario.RRHHEvaluacion + "', " +
                                                                "'" + pUsuario.RRHHCargo + "', " +
                                                                "'" + pUsuario.RRHHAsignarHorario + "', " +
                                                                "'" + pUsuario.RRHHMatrizIdeal + "', " +
                                                                "'" + pUsuario.RRHHHorasNocturnas + "', " +
                                                                "'" + pUsuario.RRHHFormacion + "', " +
                                                                "'" + pUsuario.RRHHFormacionConfiguracion + "', " +
                                                                "'" + pUsuario.ComProveedor + "', " +
                                                                "'" + pUsuario.ComTipoProveedor + "', " +
                                                                "'" + pUsuario.ComGrupoProveedor + "', " +
                                                                "'" + pUsuario.InvArticulo + "', " +
                                                                "'" + pUsuario.InvUnidadMedida + "', " +
                                                                "'" + pUsuario.ComOrdenCompra + "', " +
                                                                "'" + pUsuario.ComAprobarOrdenCompra + "', " +
                                                                "'" + pUsuario.ComEliminarOrdenCompra + "', " +
                                                                "'" + pUsuario.ComHistoricoDeEvaluacion + "', " +
                                                                "'" + pUsuario.ComReporte + "', " +
                                                                "'" + pUsuario.ComRequisicionDeCompra + "', " +
                                                                "'" + pUsuario.ComAprobarRequisicionDeCompra + "', " +
                                                                "'" + pUsuario.ComPrioridadRequisicionDeCompra + "', " +
                                                                "'" + pUsuario.ComCondicionPago + "', " +
                                                                "'" + pUsuario.ComRecepcion + "', " +
                                                                "'" + pUsuario.ComEvaluaciones + "', " +
                                                                "'" + pUsuario.ComAspecto + "', " +
                                                                "'" + pUsuario.ComRequisito + "', " +
            #region Administración
            #region Banco
                                                                "'" + pUsuario.AdmBanco + "', " +
                                                                "'" + pUsuario.AdmDisponibilidad + "', " +
            #endregion
            #endregion
                                                                "" + (pUsuario.Activo ? 1 : 0) + "" +
                                                                ")", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pUsuario.UserName, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(genUsuario pUsuario, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update genUsuario " +
                                                       "set ProCausaParada = '" + pUsuario.ProCausaParada + "', " +
                                                           "ProTipoAusencia = '" + pUsuario.ProTipoAusencia + "', " + 
                                                           "ProGrupoCausaParada = '" + pUsuario.ProGrupoCausaParada + "', " +
                                                           "ProLaminadora = '" + pUsuario.ProLaminadora + "', " +
                                                           "ProMaquina = '" + pUsuario.ProMaquina + "', " +
                                                           "proArticuloPlanta = '" + pUsuario.ProArticuloPlanta + "', " +
                                                           "ProMolde = '" + pUsuario.ProMolde + "', " +
                                                           "ProPlanta = '" + pUsuario.ProPlanta + "', " +
                                                           "ProRoles = '" + pUsuario.ProRoles + "', " +
                                                           "ProTurno = '" + pUsuario.ProTurno + "', " +
                                                           "ProCategoria = '" + pUsuario.ProCategoria + "', " +
                                                           "ProProducto = '" + pUsuario.ProProducto + "', " +
                                                           "ProTipoEmpaque = '" + pUsuario.ProTipoEmpaque + "', " +
                                                           "produccionPS = '" + pUsuario.ProduccionPS + "', " +
                                                           "programaPS = '" + pUsuario.ProgramaPS + "', " +
                                                           "consultaPS = '" + pUsuario.ConsultaPS + "', " +
                                                           "reportesPS = '" + pUsuario.ReportesPS + "', " +
                                                           "produccionPP = '" + pUsuario.ProduccionPP + "', " +
                                                           "programaPP = '" + pUsuario.ProgramaPP + "', " +
                                                           "consultaPP = '" + pUsuario.ConsultaPP + "', " +
                                                           "reportesPP = '" + pUsuario.ReportesPP + "', " +
                                                           "produccionPP2 = '" + pUsuario.ProduccionPP2 + "', " +
                                                           "programaPP2 = '" + pUsuario.ProgramaPP2 + "', " +
                                                           "consultaPP2 = '" + pUsuario.ConsultaPP2 + "', " +
                                                           "reportesPP2 = '" + pUsuario.ReportesPP2 + "', " +
                                                           "mttoCuotas = '" + pUsuario.MttoCuotas + "', " +
                                                           "resultadosRutas = '" + pUsuario.ResultadosRutas + "', " +
                                                           "efectividadOperaciones = '" + pUsuario.EfectividadOperaciones + "', " +
                                                           "laminacionPS = '" + pUsuario.LaminacionPS + "', " +
                                                           "laminacionPP = '" + pUsuario.LaminacionPP + "', " +
                                                           "AusenciasPS = '" + pUsuario.AusenciasPS + "', " +
                                                           "AusenciasPP = '" + pUsuario.AusenciasPP + "', " +
                                                           "AusenciasPP2 = '" + pUsuario.AusenciasPP2 + "', " +
                                                           "TableroIndicadores = '" + pUsuario.TableroIndicadores + "', " +
                                                           "ProMateriaPrima = '" + pUsuario.ProMateriaPrima + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "comProveedor = '" + pUsuario.ComProveedor + "', " +
                                                           "comTipoProveedor = '" + pUsuario.ComTipoProveedor + "', " +
                                                           "comGrupoProveedor = '" + pUsuario.ComGrupoProveedor + "', " +
                                                           "invArticulo = '" + pUsuario.InvArticulo + "', " +
                                                           "invUnidadMedida = '" + pUsuario.InvUnidadMedida + "', " +
                                                           "venCuotas = '" + pUsuario.VenCuotas + "', " +
                                                           "VenCobranza = '" + pUsuario.VenCobranza + "', " +
                                                           "venAvisoDeCobro = '" + pUsuario.VenAvisoDeCobro + "', " +
                                                           "VenUsuarioRuta = '" + pUsuario.VenUsuarioRuta + "', " +
                                                           "VenAspecto = '" + pUsuario.VenAspecto + "', " +
                                                           "VenEvaluacionClienteTransportista = '" + pUsuario.VenEvaluacionClienteTransportista + "', " +
                                                           "VenTransporte = '" + pUsuario.VenTrasnporte + "', " +
                                                           "invAlmacen = '" + pUsuario.InvAlmacen + "', " +
                                                           "invMovimiento = '" + pUsuario.InvMovimiento + "', " +
                                                           "invTransferencia = '" + pUsuario.InvTransferencia + "', " +
                                                           "invTipoAlmacen = '" + pUsuario.InvTipoAlmacen + "', " +
                                                           "invTipoMovimiento = '" + pUsuario.InvTipoMovimiento + "', " +
                                                           "invAjuste = '" + pUsuario.InvAjuste + "', " +
                                                           "invAprobarAjuste = '" + pUsuario.InvAprobarAjuste + "', " +
                                                           "invProductoCartonBolsa = '" + pUsuario.InvProductoCartonBolsa + "', " +
                                                           "invRequisicion = '" + pUsuario.InvRequisicion + "', " +
                                                           "invExistencia = '" + pUsuario.InvExistencia + "', " +
                                                           "invMateriaPrimaRequisicion = '" + pUsuario.InvMateriaPrimaRequisicion + "', " +
                                                           "invMateriaPrimaDevolucion = '" + pUsuario.InvMateriaPrimaDevolucion + "', " +
                                                           "invMateriaPrimaExistencia = '" + pUsuario.InvMateriaPrimaExistencia + "', " +
                                                           "invMateriaPrimaTraslados = '" + pUsuario.InvMateriaPrimaTraslados + "', " +
                                                           "InvMateriaPrimaRecepcion = '" + pUsuario.InvMateriaPrimaRecepcion + "', " +
                                                           "InvProductoTerminadoEstructura = '" + pUsuario.InvProductoTerminadoEstructura + "', " +
                                                           "InvProductoTerminadoMovimiento = '" + pUsuario.InvProductoTerminadoMovimiento + "', " +
                                                           "InvProductoTerminadoExistencia = '" + pUsuario.InvProductoTerminadoExistencia + "', " +
                                                           "invAprobarTransferencia = '" + pUsuario.InvAprobarTransferencia + "', " +
                                                           "InvArticuloTipoMateriaPrima = '" + pUsuario.InvArticuloTipoMateriaPrima + "', " +
                                                           "ManAusencias = '" + pUsuario.ManAusencias + "', " +
                                                           "opeExistenciaInventario = '" + pUsuario.OpeExistenciaInventario + "', " +
                                                           "OpeAprobarProgramaDeProduccion = '" + pUsuario.OpeAprobarProgramaDeProduccion + "', " +
                                                           "SisSolicitud = '" + pUsuario.SisSolicitud + "', " +
                                                           "SisRevisionDeSolicitud = '" + pUsuario.SisRevisionDeSolicitud + "', " +
                                                           "sgc = '" + pUsuario.SGC + "', " +
                                                           "sgcEstadoAccion = '" + pUsuario.SgcEstadoAccion + "', " +
                                                           "sgcTipoAccion = '" + pUsuario.SgcTipoAccion + "', " +
                                                           "sgcProceso = '" + pUsuario.SgcProceso + "', " +
                                                           "sgcAreaImpacto = '" + pUsuario.SgcAreaImpacto + "', " +
                                                           "sgcViaDeteccion = '" + pUsuario.SgcViaDeteccion + "', " +
                                                           "sgcAccion = '" + pUsuario.SgcAccion + "', " +
                                                           "sgcSeguimientoAccion = '" + pUsuario.SgcSeguimientoAccion + "', " +
                                                           "sgcCerrarAccion = '" + pUsuario.SgcCerrarAccion + "', " +
                                                           "sgcUsuarioProceso = '" + pUsuario.SgcUsuarioProceso + "', " +
                                                           "sgcAvanceAccion = '" + pUsuario.SgcAvanceAccion + "', " +
                                                           "sgcTipoProductoNoConforme = '" + pUsuario.SgcTipoProductoNoConforme + "', " +
                                                           "sgcAtributosDeCalidad = '" + pUsuario.SgcAtributosDeCalidad + "', " +
                                                           "sgcAnalisisDeAtributos = '" + pUsuario.SgcAnalisisDeAtributos + "', " +
                                                           "SgcAccionesParaComite = '" + pUsuario.SgcAccionesParaComite + "', " +
                                                           "SgcIndicador = '" + pUsuario.SgcIndicador + "', " +
                                                           "RRHHAusencia = '" + pUsuario.RRHHAusencia + "', " +
                                                           "RRHHReporte = '" + pUsuario.RRHHReporte + "', " +
                                                           "RRHHTrabajador = '" + pUsuario.RRHHTrabajador + "', " +
                                                           "RRHHNivel = '" + pUsuario.RRHHNivel + "', " +
                                                           "RRHHFactor = '" + pUsuario.RRHHFactor + "', " +
                                                           "RRHHPeriodo = '" + pUsuario.RRHHPeriodo + "', " +
                                                           "RRHHRango = '" + pUsuario.RRHHRango + "', " +
                                                           "RRHHEvaluacion = '" + pUsuario.RRHHEvaluacion + "', " +
                                                           "RRHHCargo = '" + pUsuario.RRHHCargo + "', " +
                                                           "RRHHAsignarHorario = '" + pUsuario.RRHHAsignarHorario + "', " +
                                                           "RRHHMatrizIdeal = '" + pUsuario.RRHHMatrizIdeal + "', " +
                                                           "RRHHHorasNocturnas = '" + pUsuario.RRHHHorasNocturnas + "', " +
                                                           "RRHHFormacion = '" + pUsuario.RRHHFormacion + "', " +
                                                           "RRHHFormacionConfiguracion = '" + pUsuario.RRHHFormacionConfiguracion + "', " +
                                                           "comOrdenCompra = '" + pUsuario.ComOrdenCompra + "', " +
                                                           "comOrdenCompra = '" + pUsuario.ComOrdenCompra + "', " +
                                                           "comAprobarOrdenCompra = '" + pUsuario.ComAprobarOrdenCompra + "', " +
                                                           "comEliminarOrdenCompra = '" + pUsuario.ComEliminarOrdenCompra + "', " +
                                                           "ComHistoricoDeEvaluacion = '" + pUsuario.ComHistoricoDeEvaluacion + "', " +
                                                           "ComReporte = '" + pUsuario.ComReporte + "', " +
                                                           "ComRequisicionDeCompra = '" + pUsuario.ComRequisicionDeCompra + "', " +
                                                           "ComAprobarRequisicionDeCompra = '" + pUsuario.ComAprobarRequisicionDeCompra + "', " +
                                                           "ComPrioridadRequisicionDeCompra = '" + pUsuario.ComPrioridadRequisicionDeCompra + "', " +
                                                           "comCondicionPago = '" + pUsuario.ComCondicionPago + "', " +
                                                           "comRecepcion = '" + pUsuario.ComRecepcion + "', " +
                                                           "comEvaluaciones = '" + pUsuario.ComEvaluaciones + "', " +
                                                           "comAspecto = '" + pUsuario.ComAspecto + "', " +
                                                           "comRequisito = '" + pUsuario.ComRequisito + "', " +
            #region Administración
            #region Banco
                                                        "AdmBanco = '" + pUsuario.AdmBanco + "', " +
                                                        "AdmDisponibilidad = '" + pUsuario.AdmDisponibilidad + "', " +
            #endregion
            #endregion
                                                           "usuario = '" + pUsuario.Usuario + "', " +
                                                           "email = '" + pUsuario.Email + "', " +
                                                           "nombre = '" + pUsuario.Nombre + "', " +
                                                           "Activo = " + (pUsuario.Activo ? 1 : 0) + " " +
                                                       "where UserName = '" + pUsuario.UserName + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comActualizar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pUsuario.UserName, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(string pUserName, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from genUsuario " +
                                                       "where UserName = " + pUserName, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comBorrar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorBorrandoRegistro, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static genUsuario Buscar(string pUserName, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * " +
                                                       "from genUsuario " +
                                                       "where UserName = '" + pUserName + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    genUsuario _usuario = new genUsuario
                    {
                        UserName = dr["UserName"].ToString(),
                        Email = dr["email"].ToString(),
                        Nombre = dr["nombre"].ToString(),
                        ProCausaParada = dr["ProCausaParada"].ToString(),
                        ProTipoAusencia = dr["ProTipoAusencia"].ToString(),
                        ProGrupoCausaParada = dr["ProGrupoCausaParada"].ToString(),
                        ProLaminadora = dr["ProLaminadora"].ToString(),
                        ProMaquina = dr["ProMaquina"].ToString(),
                        ProArticuloPlanta = dr["proArticuloPlanta"].ToString(),
                        ProMolde = dr["ProMolde"].ToString(),
                        ProPlanta = dr["ProPlanta"].ToString(),
                        ProRoles = dr["ProRoles"].ToString(),
                        ProTurno = dr["ProTurno"].ToString(),
                        ProCategoria = dr["ProCategoria"].ToString(),
                        ProProducto = dr["ProProducto"].ToString(),
                        ProTipoEmpaque = dr["ProTipoEmpaque"].ToString(),
                        OpeExistenciaInventario = dr["opeExistenciaInventario"].ToString(),
                        OpeAprobarProgramaDeProduccion = dr["OpeAprobarProgramaDeProduccion"].ToString(),
                        ProduccionPS = dr["produccionPS"].ToString(),
                        ProgramaPS = dr["programaPS"].ToString(),
                        ConsultaPS = dr["consultaPS"].ToString(),
                        ReportesPS = dr["reportesPS"].ToString(),
                        ProduccionPP = dr["produccionPP"].ToString(),
                        ProgramaPP = dr["programaPP"].ToString(),
                        ConsultaPP = dr["consultaPP"].ToString(),
                        ReportesPP = dr["reportesPP"].ToString(),
                        ProduccionPP2 = dr["produccionPP2"].ToString(),
                        ProgramaPP2 = dr["programaPP2"].ToString(),
                        ConsultaPP2 = dr["consultaPP2"].ToString(),
                        ReportesPP2 = dr["reportesPP2"].ToString(),
                        MttoCuotas = dr["mttoCuotas"].ToString(),
                        ResultadosRutas = dr["resultadosRutas"].ToString(),
                        EfectividadOperaciones = dr["efectividadOperaciones"].ToString(),
                        LaminacionPS = dr["laminacionPS"].ToString(),
                        LaminacionPP = dr["laminacionPP"].ToString(),
                        AusenciasPS = dr["AusenciasPS"].ToString(),
                        AusenciasPP = dr["AusenciasPP"].ToString(),
                        AusenciasPP2 = dr["AusenciasPP2"].ToString(),
                        TableroIndicadores = dr["tableroIndicadores"].ToString(),
                        ProMateriaPrima = dr["ProMateriaPrima"].ToString(),
                        VenCuotas = dr["venCuotas"].ToString(),
                        VenAvisoDeCobro = dr["VenAvisoDeCobro"].ToString(),
                        VenCobranza = dr["VenCobranza"].ToString(),
                        VenUsuarioRuta = dr["VenUsuarioRuta"].ToString(),
                        VenAspecto = dr["VenAspecto"].ToString(),
                        VenEvaluacionClienteTransportista = dr["VenEvaluacionClienteTransportista"].ToString(),
                        VenTrasnporte = dr["VenTransporte"].ToString(),
                        InvAlmacen = dr["invAlmacen"].ToString(),
                        InvMovimiento = dr["invMovimiento"].ToString(),
                        InvTransferencia = dr["invTransferencia"].ToString(),
                        InvTipoAlmacen = dr["InvTipoAlmacen"].ToString(),
                        InvTipoMovimiento = dr["InvTipoMovimiento"].ToString(),
                        InvAjuste = dr["InvAjuste"].ToString(),
                        InvAprobarAjuste = dr["InvAprobarAjuste"].ToString(),
                        InvProductoCartonBolsa = dr["InvProductoCartonBolsa"].ToString(),
                        InvRequisicion = dr["InvRequisicion"].ToString(),
                        InvExistencia = dr["InvExistencia"].ToString(),
                        InvMateriaPrimaRequisicion = dr["invMateriaPrimaRequisicion"].ToString(),
                        InvMateriaPrimaDevolucion = dr["invMateriaPrimaDevolucion"].ToString(),
                        InvMateriaPrimaExistencia = dr["invMateriaPrimaExistencia"].ToString(),
                        InvMateriaPrimaTraslados = dr["invMateriaPrimaTraslados"].ToString(),
                        InvMateriaPrimaRecepcion = dr["InvMateriaPrimaRecepcion"].ToString(),
                        InvProductoTerminadoEstructura = dr["InvProductoTerminadoEstructura"].ToString(),
                        InvProductoTerminadoMovimiento = dr["InvProductoTerminadoMovimiento"].ToString(),
                        InvProductoTerminadoExistencia = dr["InvProductoTerminadoExistencia"].ToString(),
                        InvAprobarTransferencia = dr["invAprobarTransferencia"].ToString(),
                        InvArticuloTipoMateriaPrima = dr["InvArticuloTipoMateriaPrima"].ToString(),
                        ManAusencias = dr["ManAusencias"].ToString(),
                        SisSolicitud = dr["SisSolicitud"].ToString(),
                        SisRevisionDeSolicitud = dr["SisRevisionDeSolicitud"].ToString(),
                        SGC = dr["sgc"].ToString(),
                        SgcEstadoAccion = dr["sgcEstadoAccion"].ToString(),
                        SgcTipoAccion = dr["sgcTipoAccion"].ToString(),
                        SgcProceso = dr["sgcProceso"].ToString(),
                        SgcAreaImpacto = dr["sgcAreaImpacto"].ToString(),
                        SgcViaDeteccion = dr["sgcViaDeteccion"].ToString(),
                        SgcAccion = dr["sgcAccion"].ToString(),
                        SgcSeguimientoAccion = dr["sgcSeguimientoAccion"].ToString(),
                        SgcCerrarAccion = dr["sgcCerrarAccion"].ToString(),
                        SgcUsuarioProceso = dr["sgcUsuarioProceso"].ToString(),
                        SgcAvanceAccion = dr["sgcAvanceAccion"].ToString(),
                        SgcTipoProductoNoConforme = dr["sgcTipoProductoNoConforme"].ToString(),
                        SgcAtributosDeCalidad = dr["sgcAtributosDeCalidad"].ToString(),
                        SgcAnalisisDeAtributos = dr["sgcAnalisisDeAtributos"].ToString(),
                        SgcAccionesParaComite = dr["SgcAccionesParaComite"].ToString(),
                        SgcIndicador = dr["SgcIndicador"].ToString(),
                        RRHHAusencia = dr["RRHHAusencia"].ToString(),
                        RRHHReporte = dr["RRHHReporte"].ToString(),
                        RRHHTrabajador = dr["RRHHTrabajador"].ToString(),
                        RRHHNivel = dr["RRHHNivel"].ToString(),
                        RRHHFactor = dr["RRHHFactor"].ToString(),
                        RRHHPeriodo = dr["RRHHPeriodo"].ToString(),
                        RRHHRango = dr["RRHHRango"].ToString(),
                        RRHHEvaluacion = dr["RRHHEvaluacion"].ToString(),
                        RRHHCargo = dr["RRHHCargo"].ToString(),
                        RRHHAsignarHorario = dr["RRHHAsignarHorario"].ToString(),
                        RRHHMatrizIdeal = dr["RRHHMatrizIdeal"].ToString(),
                        RRHHHorasNocturnas = dr["RRHHHorasNocturnas"].ToString(),
                        RRHHFormacion = dr["RRHHFormacion"].ToString(),
                        RRHHFormacionConfiguracion = dr["RRHHFormacionConfiguracion"].ToString(),
                        InvArticulo = dr["invArticulo"].ToString(),
                        InvUnidadMedida = dr["invUnidadMedida"].ToString(),
                        ComAprobarRequisicionDeCompra = dr["ComAprobarRequisicionDeCompra"].ToString(),
                        ComPrioridadRequisicionDeCompra = dr["ComPrioridadRequisicionDeCompra"].ToString(),
                        #region Compras
                        #region Proveedor
                        ComProveedor = dr["comProveedor"].ToString(),
                        ComTipoProveedor = dr["comTipoProveedor"].ToString(),
                        ComGrupoProveedor = dr["comGrupoProveedor"].ToString(),
                        ComRequisito = dr["comRequisito"].ToString(),
                        ComEvaluaciones = dr["comEvaluaciones"].ToString(),
                        #endregion
                        #region Oc
                        ComOrdenCompra = dr["comOrdenCompra"].ToString(),
                        ComRecepcion = dr["comRecepcion"].ToString(),
                        ComCondicionPago = dr["comCondicionPago"].ToString(),
                        ComAprobarOrdenCompra = dr["comAprobarOrdenCompra"].ToString(),
                        ComEliminarOrdenCompra = dr["comEliminarOrdenCompra"].ToString(),
                        ComRequisicionDeCompra = dr["ComRequisicionDeCompra"].ToString(),
                        #endregion
                        #region Evaluación
                        ComAspecto = dr["comAspecto"].ToString(),
                        ComHistoricoDeEvaluacion = dr["ComHistoricoDeEvaluacion"].ToString(),
                        ComReporte = dr["ComReporte"].ToString(),
                        #endregion
                        #endregion
                        #region Administración
                        #region Banco
                        AdmBanco = dr["AdmBanco"].ToString(),
                        AdmDisponibilidad = dr["AdmDisponibilidad"].ToString(),
                        #endregion
                        #endregion
                        Activo = (bool)dr["activo"],
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _usuario;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static genUsuario Buscar(string pUserName)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * " +
                                                       "from genUsuario " +
                                                       "where UserName = '" + pUserName + "'", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    genUsuario _usuario = new genUsuario
                    {
                        UserName = dr["UserName"].ToString(),
                        Email = dr["email"].ToString(),
                        Nombre = dr["nombre"].ToString(),
                        ProCausaParada = dr["ProCausaParada"].ToString(),
                        ProTipoAusencia = dr["ProTipoAusencia"].ToString(),
                        ProGrupoCausaParada = dr["ProGrupoCausaParada"].ToString(),
                        ProLaminadora = dr["ProLaminadora"].ToString(),
                        ProMaquina = dr["ProMaquina"].ToString(),
                        ProArticuloPlanta = dr["proArticuloPlanta"].ToString(),
                        ProMolde = dr["ProMolde"].ToString(),
                        ProPlanta = dr["ProPlanta"].ToString(),
                        ProRoles = dr["ProRoles"].ToString(),
                        ProTurno = dr["ProTurno"].ToString(),
                        ProCategoria = dr["ProCategoria"].ToString(),
                        ProProducto = dr["ProProducto"].ToString(),
                        ProTipoEmpaque = dr["ProTipoEmpaque"].ToString(),
                        OpeExistenciaInventario = dr["opeExistenciaInventario"].ToString(),
                        OpeAprobarProgramaDeProduccion = dr["OpeAprobarProgramaDeProduccion"].ToString(),
                        ProduccionPS = dr["produccionPS"].ToString(),
                        ProgramaPS = dr["programaPS"].ToString(),
                        ConsultaPS = dr["consultaPS"].ToString(),
                        ReportesPS = dr["reportesPS"].ToString(),
                        ProduccionPP = dr["produccionPP"].ToString(),
                        ProgramaPP = dr["programaPP"].ToString(),
                        ConsultaPP = dr["consultaPP"].ToString(),
                        ReportesPP = dr["reportesPP"].ToString(),
                        ProduccionPP2 = dr["produccionPP2"].ToString(),
                        ProgramaPP2 = dr["programaPP2"].ToString(),
                        ConsultaPP2 = dr["consultaPP2"].ToString(),
                        ReportesPP2 = dr["reportesPP2"].ToString(),
                        MttoCuotas = dr["mttoCuotas"].ToString(),
                        ResultadosRutas = dr["resultadosRutas"].ToString(),
                        EfectividadOperaciones = dr["efectividadOperaciones"].ToString(),
                        LaminacionPS = dr["laminacionPS"].ToString(),
                        LaminacionPP = dr["laminacionPP"].ToString(),
                        AusenciasPS = dr["AusenciasPS"].ToString(),
                        AusenciasPP = dr["AusenciasPP"].ToString(),
                        AusenciasPP2 = dr["AusenciasPP2"].ToString(),
                        TableroIndicadores = dr["tableroIndicadores"].ToString(),
                        ProMateriaPrima = dr["ProMateriaPrima"].ToString(),
                        VenCuotas = dr["venCuotas"].ToString(),
                        VenAvisoDeCobro = dr["VenAvisoDeCobro"].ToString(),
                        VenCobranza = dr["VenCobranza"].ToString(),
                        VenUsuarioRuta = dr["VenUsuarioRuta"].ToString(),
                        VenAspecto = dr["VenAspecto"].ToString(),
                        VenEvaluacionClienteTransportista = dr["VenEvaluacionClienteTransportista"].ToString(),
                        VenTrasnporte = dr["VenTransporte"].ToString(),
                        InvAlmacen = dr["invAlmacen"].ToString(),
                        InvMovimiento = dr["invMovimiento"].ToString(),
                        InvTransferencia = dr["invTransferencia"].ToString(),
                        InvTipoAlmacen = dr["InvTipoAlmacen"].ToString(),
                        InvTipoMovimiento = dr["InvTipoMovimiento"].ToString(),
                        InvAjuste = dr["InvAjuste"].ToString(),
                        InvAprobarAjuste = dr["InvAprobarAjuste"].ToString(),
                        InvProductoCartonBolsa = dr["InvProductoCartonBolsa"].ToString(),
                        InvRequisicion = dr["InvRequisicion"].ToString(),
                        InvExistencia = dr["InvExistencia"].ToString(),
                        InvMateriaPrimaRequisicion = dr["invMateriaPrimaRequisicion"].ToString(),
                        InvMateriaPrimaDevolucion = dr["invMateriaPrimaDevolucion"].ToString(),
                        InvMateriaPrimaExistencia = dr["invMateriaPrimaExistencia"].ToString(),
                        InvMateriaPrimaTraslados = dr["invMateriaPrimaTraslados"].ToString(),
                        InvMateriaPrimaRecepcion = dr["InvMateriaPrimaRecepcion"].ToString(),
                        InvProductoTerminadoEstructura = dr["InvProductoTerminadoEstructura"].ToString(),
                        InvProductoTerminadoMovimiento = dr["InvProductoTerminadoMovimiento"].ToString(),
                        InvProductoTerminadoExistencia = dr["InvProductoTerminadoExistencia"].ToString(),
                        InvAprobarTransferencia = dr["invAprobarTransferencia"].ToString(),
                        InvArticuloTipoMateriaPrima = dr["InvArticuloTipoMateriaPrima"].ToString(),
                        ManAusencias = dr["ManAusencias"].ToString(),
                        SisSolicitud = dr["SisSolicitud"].ToString(),
                        SisRevisionDeSolicitud = dr["SisRevisionDeSolicitud"].ToString(),
                        SGC = dr["sgc"].ToString(),
                        SgcEstadoAccion = dr["sgcEstadoAccion"].ToString(),
                        SgcTipoAccion = dr["sgcTipoAccion"].ToString(),
                        SgcProceso = dr["sgcProceso"].ToString(),
                        SgcAreaImpacto = dr["sgcAreaImpacto"].ToString(),
                        SgcViaDeteccion = dr["sgcViaDeteccion"].ToString(),
                        SgcAccion = dr["sgcAccion"].ToString(),
                        SgcSeguimientoAccion = dr["sgcSeguimientoAccion"].ToString(),
                        SgcCerrarAccion = dr["sgcCerrarAccion"].ToString(),
                        SgcUsuarioProceso = dr["sgcUsuarioProceso"].ToString(),
                        SgcAvanceAccion = dr["sgcAvanceAccion"].ToString(),
                        SgcTipoProductoNoConforme = dr["sgcTipoProductoNoConforme"].ToString(),
                        SgcAtributosDeCalidad = dr["sgcAtributosDeCalidad"].ToString(),
                        SgcAnalisisDeAtributos = dr["sgcAnalisisDeAtributos"].ToString(),
                        SgcAccionesParaComite = dr["SgcAccionesParaComite"].ToString(),
                        SgcIndicador = dr["SgcIndicador"].ToString(),
                        RRHHAusencia = dr["RRHHAusencia"].ToString(),
                        RRHHReporte = dr["RRHHReporte"].ToString(),
                        RRHHTrabajador = dr["RRHHTrabajador"].ToString(),
                        RRHHNivel = dr["RRHHNivel"].ToString(),
                        RRHHFactor = dr["RRHHFactor"].ToString(),
                        RRHHPeriodo = dr["RRHHPeriodo"].ToString(),
                        RRHHRango = dr["RRHHRango"].ToString(),
                        RRHHEvaluacion = dr["RRHHEvaluacion"].ToString(),
                        RRHHCargo = dr["RRHHCargo"].ToString(),
                        RRHHAsignarHorario = dr["RRHHAsignarHorario"].ToString(),
                        RRHHMatrizIdeal = dr["RRHHMatrizIdeal"].ToString(),
                        RRHHHorasNocturnas = dr["RRHHHorasNocturnas"].ToString(),
                        RRHHFormacion = dr["RRHHFormacion"].ToString(),
                        RRHHFormacionConfiguracion = dr["RRHHFormacionConfiguracion"].ToString(),
                        InvArticulo = dr["invArticulo"].ToString(),
                        InvUnidadMedida = dr["invUnidadMedida"].ToString(),
                        ComAprobarRequisicionDeCompra = dr["ComAprobarRequisicionDeCompra"].ToString(),
                        ComPrioridadRequisicionDeCompra = dr["ComPrioridadRequisicionDeCompra"].ToString(),
                        #region Compras
                        #region Proveedor
                        ComProveedor = dr["comProveedor"].ToString(),
                        ComTipoProveedor = dr["comTipoProveedor"].ToString(),
                        ComGrupoProveedor = dr["comGrupoProveedor"].ToString(),
                        ComRequisito = dr["comRequisito"].ToString(),
                        ComEvaluaciones = dr["comEvaluaciones"].ToString(),
                        #endregion
                        #region Oc
                        ComOrdenCompra = dr["comOrdenCompra"].ToString(),
                        ComRecepcion = dr["comRecepcion"].ToString(),
                        ComCondicionPago = dr["comCondicionPago"].ToString(),
                        ComAprobarOrdenCompra = dr["comAprobarOrdenCompra"].ToString(),
                        ComEliminarOrdenCompra = dr["comEliminarOrdenCompra"].ToString(),
                        ComRequisicionDeCompra = dr["ComRequisicionDeCompra"].ToString(),
                        #endregion
                        #region Evaluación
                        ComAspecto = dr["comAspecto"].ToString(),
                        ComHistoricoDeEvaluacion = dr["ComHistoricoDeEvaluacion"].ToString(),
                        ComReporte = dr["ComReporte"].ToString(),
                        #endregion
                        #endregion
                        #region Administración
                        #region Banco
                        AdmBanco = dr["AdmBanco"].ToString(),
                        AdmDisponibilidad = dr["AdmDisponibilidad"].ToString(),
                        #endregion
                        #endregion
                        Activo = (bool)dr["activo"],
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    _conexion.ConexionZupla.Close();
                    return _usuario;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<genUsuario> ObtenerTodos()
        {
            List<genUsuario> _usuarios = new List<genUsuario>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * " +
                                                             "from genUsuario", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    genUsuario _usuario = new genUsuario
                    {
                        UserName = dr["UserName"].ToString(),
                        Email = dr["email"].ToString(),
                        Nombre = dr["nombre"].ToString(),
                        ProCausaParada = dr["ProCausaParada"].ToString(),
                        ProTipoAusencia = dr["ProTipoAusencia"].ToString(),
                        ProGrupoCausaParada = dr["ProGrupoCausaParada"].ToString(),
                        ProLaminadora = dr["ProLaminadora"].ToString(),
                        ProMaquina = dr["ProMaquina"].ToString(),
                        ProArticuloPlanta = dr["proArticuloPlanta"].ToString(),
                        ProMolde = dr["ProMolde"].ToString(),
                        ProPlanta = dr["ProPlanta"].ToString(),
                        ProRoles = dr["ProRoles"].ToString(),
                        ProTurno = dr["ProTurno"].ToString(),
                        ProCategoria = dr["ProCategoria"].ToString(),
                        ProProducto = dr["ProProducto"].ToString(),
                        ProTipoEmpaque = dr["ProTipoEmpaque"].ToString(),
                        OpeExistenciaInventario = dr["opeExistenciaInventario"].ToString(),
                        OpeAprobarProgramaDeProduccion = dr["OpeAprobarProgramaDeProduccion"].ToString(),
                        ProduccionPS = dr["produccionPS"].ToString(),
                        ProgramaPS = dr["programaPS"].ToString(),
                        ConsultaPS = dr["consultaPS"].ToString(),
                        ReportesPS = dr["reportesPS"].ToString(),
                        ProduccionPP = dr["produccionPP"].ToString(),
                        ProgramaPP = dr["programaPP"].ToString(),
                        ConsultaPP = dr["consultaPP"].ToString(),
                        ReportesPP = dr["reportesPP"].ToString(),
                        ProduccionPP2 = dr["produccionPP2"].ToString(),
                        ProgramaPP2 = dr["programaPP2"].ToString(),
                        ConsultaPP2 = dr["consultaPP2"].ToString(),
                        ReportesPP2 = dr["reportesPP2"].ToString(),
                        MttoCuotas = dr["mttoCuotas"].ToString(),
                        ResultadosRutas = dr["resultadosRutas"].ToString(),
                        EfectividadOperaciones = dr["efectividadOperaciones"].ToString(),
                        LaminacionPS = dr["laminacionPS"].ToString(),
                        LaminacionPP = dr["laminacionPP"].ToString(),
                        AusenciasPS = dr["AusenciasPS"].ToString(),
                        AusenciasPP = dr["AusenciasPP"].ToString(),
                        AusenciasPP2 = dr["AusenciasPP2"].ToString(),
                        TableroIndicadores = dr["tableroIndicadores"].ToString(),
                        ProMateriaPrima = dr["ProMateriaPrima"].ToString(),
                        VenCuotas = dr["venCuotas"].ToString(),
                        VenCobranza = dr["VenCobranza"].ToString(),
                        VenAvisoDeCobro = dr["VenAvisoDeCobro"].ToString(),
                        VenUsuarioRuta = dr["VenUsuarioRuta"].ToString(),
                        VenAspecto = dr["VenAspecto"].ToString(),
                        VenTrasnporte = dr["VenTransporte"].ToString(),
                        VenEvaluacionClienteTransportista = dr["VenEvaluacionClienteTransportista"].ToString(),
                        InvAlmacen = dr["invAlmacen"].ToString(),
                        InvMovimiento = dr["invMovimiento"].ToString(),
                        InvTransferencia = dr["invTransferencia"].ToString(),
                        InvTipoAlmacen = dr["InvTipoAlmacen"].ToString(),
                        InvTipoMovimiento = dr["InvTipoMovimiento"].ToString(),
                        InvAjuste = dr["InvAjuste"].ToString(),
                        InvAprobarAjuste = dr["InvAprobarAjuste"].ToString(),
                        InvProductoCartonBolsa = dr["InvProductoCartonBolsa"].ToString(),
                        InvRequisicion = dr["InvRequisicion"].ToString(),
                        InvExistencia = dr["InvExistencia"].ToString(),
                        InvMateriaPrimaRequisicion = dr["invMateriaPrimaRequisicion"].ToString(),
                        InvMateriaPrimaDevolucion = dr["invMateriaPrimaDevolucion"].ToString(),
                        InvMateriaPrimaExistencia = dr["invMateriaPrimaExistencia"].ToString(),
                        InvMateriaPrimaTraslados = dr["invMateriaPrimaTraslados"].ToString(),
                        InvMateriaPrimaRecepcion = dr["InvMateriaPrimaRecepcion"].ToString(),
                        InvProductoTerminadoEstructura = dr["InvProductoTerminadoEstructura"].ToString(),
                        InvProductoTerminadoMovimiento = dr["InvProductoTerminadoMovimiento"].ToString(),
                        InvProductoTerminadoExistencia = dr["InvProductoTerminadoExistencia"].ToString(),
                        InvAprobarTransferencia = dr["invAprobarTransferencia"].ToString(),
                        InvArticuloTipoMateriaPrima = dr["InvArticuloTipoMateriaPrima"].ToString(),
                        ManAusencias = dr["ManAusencias"].ToString(),
                        SisSolicitud = dr["SisSolicitud"].ToString(),
                        SisRevisionDeSolicitud = dr["SisRevisionDeSolicitud"].ToString(),
                        SGC = dr["sgc"].ToString(),
                        SgcEstadoAccion = dr["sgcEstadoAccion"].ToString(),
                        SgcTipoAccion = dr["sgcTipoAccion"].ToString(),
                        SgcProceso = dr["sgcProceso"].ToString(),
                        SgcAreaImpacto = dr["sgcAreaImpacto"].ToString(),
                        SgcViaDeteccion = dr["sgcViaDeteccion"].ToString(),
                        SgcAccion = dr["sgcAccion"].ToString(),
                        SgcSeguimientoAccion = dr["sgcSeguimientoAccion"].ToString(),
                        SgcCerrarAccion = dr["sgcCerrarAccion"].ToString(),
                        SgcUsuarioProceso = dr["sgcUsuarioProceso"].ToString(),
                        SgcAvanceAccion = dr["sgcAvanceAccion"].ToString(),
                        SgcTipoProductoNoConforme = dr["sgcTipoProductoNoConforme"].ToString(),
                        SgcAtributosDeCalidad = dr["sgcAtributosDeCalidad"].ToString(),
                        SgcAnalisisDeAtributos = dr["sgcAnalisisDeAtributos"].ToString(),
                        SgcAccionesParaComite = dr["SgcAccionesParaComite"].ToString(),
                        SgcIndicador = dr["SgcIndicador"].ToString(),
                        RRHHAusencia = dr["RRHHAusencia"].ToString(),
                        RRHHReporte = dr["RRHHReporte"].ToString(),
                        RRHHTrabajador = dr["RRHHTrabajador"].ToString(),
                        RRHHNivel = dr["RRHHNivel"].ToString(),
                        RRHHFactor = dr["RRHHFactor"].ToString(),
                        RRHHPeriodo = dr["RRHHPeriodo"].ToString(),
                        RRHHRango = dr["RRHHRango"].ToString(),
                        RRHHEvaluacion = dr["RRHHEvaluacion"].ToString(),
                        RRHHCargo = dr["RRHHCargo"].ToString(),
                        RRHHAsignarHorario = dr["RRHHAsignarHorario"].ToString(),
                        RRHHMatrizIdeal = dr["RRHHMatrizIdeal"].ToString(),
                        RRHHHorasNocturnas = dr["RRHHHorasNocturnas"].ToString(),
                        RRHHFormacion = dr["RRHHFormacion"].ToString(),
                        RRHHFormacionConfiguracion = dr["RRHHFormacionConfiguracion"].ToString(),
                        InvArticulo = dr["invArticulo"].ToString(),
                        InvUnidadMedida = dr["invUnidadMedida"].ToString(),
                        ComAprobarRequisicionDeCompra = dr["ComAprobarRequisicionDeCompra"].ToString(),
                        ComPrioridadRequisicionDeCompra = dr["ComPrioridadRequisicionDeCompra"].ToString(),
                        #region Compras
                        #region Proveedor
                        ComProveedor = dr["comProveedor"].ToString(),
                        ComTipoProveedor = dr["comTipoProveedor"].ToString(),
                        ComGrupoProveedor = dr["comGrupoProveedor"].ToString(),
                        ComRequisito = dr["comRequisito"].ToString(),
                        ComEvaluaciones = dr["comEvaluaciones"].ToString(),
                        #endregion
                        #region Oc
                        ComOrdenCompra = dr["comOrdenCompra"].ToString(),
                        ComRecepcion = dr["comRecepcion"].ToString(),
                        ComCondicionPago = dr["comCondicionPago"].ToString(),
                        ComAprobarOrdenCompra = dr["comAprobarOrdenCompra"].ToString(),
                        ComEliminarOrdenCompra = dr["comEliminarOrdenCompra"].ToString(),
                        ComRequisicionDeCompra = dr["ComRequisicionDeCompra"].ToString(),
                        #endregion
                        #region Evaluación
                        ComAspecto = dr["comAspecto"].ToString(),
                        ComHistoricoDeEvaluacion = dr["ComHistoricoDeEvaluacion"].ToString(),
                        ComReporte = dr["ComReporte"].ToString(),
                        #endregion
                        #endregion
                        #region Administración
                        #region Banco
                        AdmBanco = dr["AdmBanco"].ToString(),
                        AdmDisponibilidad = dr["AdmDisponibilidad"].ToString(),
                        #endregion
                        #endregion
                        Activo = dr["activo"].ToString() == "True",
                        Usuario = dr["usuario"].ToString()
                    };
                    _usuarios.Add(_usuario);
                }
                return _usuarios;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<genUsuario> ObtenerTodos(Conexion pConexion)
        {
            List<genUsuario> _usuarios = new List<genUsuario>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * " +
                                                             "from genUsuario", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    genUsuario _usuario = new genUsuario
                    {
                        UserName = dr["UserName"].ToString(),
                        Email = dr["email"].ToString(),
                        Nombre = dr["nombre"].ToString(),
                        ProCausaParada = dr["ProCausaParada"].ToString(),
                        ProTipoAusencia = dr["ProTipoAusencia"].ToString(),
                        ProGrupoCausaParada = dr["ProGrupoCausaParada"].ToString(),
                        ProLaminadora = dr["ProLaminadora"].ToString(),
                        ProMaquina = dr["ProMaquina"].ToString(),
                        ProArticuloPlanta = dr["proArticuloPlanta"].ToString(),
                        ProMolde = dr["ProMolde"].ToString(),
                        ProPlanta = dr["ProPlanta"].ToString(),
                        ProRoles = dr["ProRoles"].ToString(),
                        ProTurno = dr["ProTurno"].ToString(),
                        ProCategoria = dr["ProCategoria"].ToString(),
                        ProProducto = dr["ProProducto"].ToString(),
                        ProTipoEmpaque = dr["ProTipoEmpaque"].ToString(),
                        OpeExistenciaInventario = dr["opeExistenciaInventario"].ToString(),
                        OpeAprobarProgramaDeProduccion = dr["OpeAprobarProgramaDeProduccion"].ToString(),
                        ProduccionPS = dr["produccionPS"].ToString(),
                        ProgramaPS = dr["programaPS"].ToString(),
                        ConsultaPS = dr["consultaPS"].ToString(),
                        ReportesPS = dr["reportesPS"].ToString(),
                        ProduccionPP = dr["produccionPP"].ToString(),
                        ProgramaPP = dr["programaPP"].ToString(),
                        ConsultaPP = dr["consultaPP"].ToString(),
                        ReportesPP = dr["reportesPP"].ToString(),
                        ProduccionPP2 = dr["produccionPP2"].ToString(),
                        ProgramaPP2 = dr["programaPP2"].ToString(),
                        ConsultaPP2 = dr["consultaPP2"].ToString(),
                        ReportesPP2 = dr["reportesPP2"].ToString(),
                        MttoCuotas = dr["mttoCuotas"].ToString(),
                        ResultadosRutas = dr["resultadosRutas"].ToString(),
                        EfectividadOperaciones = dr["efectividadOperaciones"].ToString(),
                        LaminacionPS = dr["laminacionPS"].ToString(),
                        LaminacionPP = dr["laminacionPP"].ToString(),
                        AusenciasPS = dr["AusenciasPS"].ToString(),
                        AusenciasPP = dr["AusenciasPP"].ToString(),
                        AusenciasPP2 = dr["AusenciasPP2"].ToString(),
                        TableroIndicadores = dr["tableroIndicadores"].ToString(),
                        ProMateriaPrima = dr["ProMateriaPrima"].ToString(),
                        VenCuotas = dr["venCuotas"].ToString(),
                        VenCobranza = dr["VenCobranza"].ToString(),
                        VenAvisoDeCobro = dr["VenAvisoDeCobro"].ToString(),
                        VenUsuarioRuta = dr["VenUsuarioRuta"].ToString(),
                        VenAspecto = dr["VenAspecto"].ToString(),
                        VenTrasnporte = dr["VenTransporte"].ToString(),
                        VenEvaluacionClienteTransportista = dr["VenEvaluacionClienteTransportista"].ToString(),
                        InvAlmacen = dr["invAlmacen"].ToString(),
                        InvMovimiento = dr["invMovimiento"].ToString(),
                        InvTransferencia = dr["invTransferencia"].ToString(),
                        InvTipoAlmacen = dr["InvTipoAlmacen"].ToString(),
                        InvTipoMovimiento = dr["InvTipoMovimiento"].ToString(),
                        InvAjuste = dr["InvAjuste"].ToString(),
                        InvAprobarAjuste = dr["InvAprobarAjuste"].ToString(),
                        InvProductoCartonBolsa = dr["InvProductoCartonBolsa"].ToString(),
                        InvRequisicion = dr["InvRequisicion"].ToString(),
                        InvExistencia = dr["InvExistencia"].ToString(),
                        InvMateriaPrimaRequisicion = dr["invMateriaPrimaRequisicion"].ToString(),
                        InvMateriaPrimaDevolucion = dr["invMateriaPrimaDevolucion"].ToString(),
                        InvMateriaPrimaExistencia = dr["invMateriaPrimaExistencia"].ToString(),
                        InvMateriaPrimaTraslados = dr["invMateriaPrimaTraslados"].ToString(),
                        InvMateriaPrimaRecepcion = dr["InvMateriaPrimaRecepcion"].ToString(),
                        InvProductoTerminadoEstructura = dr["InvProductoTerminadoEstructura"].ToString(),
                        InvProductoTerminadoMovimiento = dr["InvProductoTerminadoMovimiento"].ToString(),
                        InvProductoTerminadoExistencia = dr["InvProductoTerminadoExistencia"].ToString(),
                        InvAprobarTransferencia = dr["invAprobarTransferencia"].ToString(),
                        InvArticuloTipoMateriaPrima = dr["InvArticuloTipoMateriaPrima"].ToString(),
                        ManAusencias = dr["ManAusencias"].ToString(),
                        SisSolicitud = dr["SisSolicitud"].ToString(),
                        SisRevisionDeSolicitud = dr["SisRevisionDeSolicitud"].ToString(),
                        SGC = dr["sgc"].ToString(),
                        SgcEstadoAccion = dr["sgcEstadoAccion"].ToString(),
                        SgcTipoAccion = dr["sgcTipoAccion"].ToString(),
                        SgcProceso = dr["sgcProceso"].ToString(),
                        SgcAreaImpacto = dr["sgcAreaImpacto"].ToString(),
                        SgcViaDeteccion = dr["sgcViaDeteccion"].ToString(),
                        SgcAccion = dr["sgcAccion"].ToString(),
                        SgcSeguimientoAccion = dr["sgcSeguimientoAccion"].ToString(),
                        SgcCerrarAccion = dr["sgcCerrarAccion"].ToString(),
                        SgcUsuarioProceso = dr["sgcUsuarioProceso"].ToString(),
                        SgcAvanceAccion = dr["sgcAvanceAccion"].ToString(),
                        SgcTipoProductoNoConforme = dr["sgcTipoProductoNoConforme"].ToString(),
                        SgcAtributosDeCalidad = dr["sgcAtributosDeCalidad"].ToString(),
                        SgcAnalisisDeAtributos = dr["sgcAnalisisDeAtributos"].ToString(),
                        SgcAccionesParaComite = dr["SgcAccionesParaComite"].ToString(),
                        SgcIndicador = dr["SgcIndicador"].ToString(),
                        RRHHAusencia = dr["RRHHAusencia"].ToString(),
                        RRHHReporte = dr["RRHHReporte"].ToString(),
                        RRHHTrabajador = dr["RRHHTrabajador"].ToString(),
                        RRHHNivel = dr["RRHHNivel"].ToString(),
                        RRHHFactor = dr["RRHHFactor"].ToString(),
                        RRHHPeriodo = dr["RRHHPeriodo"].ToString(),
                        RRHHRango = dr["RRHHRango"].ToString(),
                        RRHHEvaluacion = dr["RRHHEvaluacion"].ToString(),
                        RRHHCargo = dr["RRHHCargo"].ToString(),
                        RRHHAsignarHorario = dr["RRHHAsignarHorario"].ToString(),
                        RRHHMatrizIdeal = dr["RRHHMatrizIdeal"].ToString(),
                        RRHHHorasNocturnas = dr["RRHHHorasNocturnas"].ToString(),
                        RRHHFormacion = dr["RRHHFormacion"].ToString(),
                        RRHHFormacionConfiguracion = dr["RRHHFormacionConfiguracion"].ToString(),
                        InvArticulo = dr["invArticulo"].ToString(),
                        InvUnidadMedida = dr["invUnidadMedida"].ToString(),
                        ComAprobarRequisicionDeCompra = dr["ComAprobarRequisicionDeCompra"].ToString(),
                        ComPrioridadRequisicionDeCompra = dr["ComPrioridadRequisicionDeCompra"].ToString(),
                        #region Compras
                        #region Proveedor
                        ComProveedor = dr["comProveedor"].ToString(),
                        ComTipoProveedor = dr["comTipoProveedor"].ToString(),
                        ComGrupoProveedor = dr["comGrupoProveedor"].ToString(),
                        ComRequisito = dr["comRequisito"].ToString(),
                        ComEvaluaciones = dr["comEvaluaciones"].ToString(),
                        #endregion
                        #region Oc
                        ComOrdenCompra = dr["comOrdenCompra"].ToString(),
                        ComRecepcion = dr["comRecepcion"].ToString(),
                        ComCondicionPago = dr["comCondicionPago"].ToString(),
                        ComAprobarOrdenCompra = dr["comAprobarOrdenCompra"].ToString(),
                        ComEliminarOrdenCompra = dr["comEliminarOrdenCompra"].ToString(),
                        ComRequisicionDeCompra = dr["ComRequisicionDeCompra"].ToString(),
                        #endregion
                        #region Evaluación
                        ComAspecto = dr["comAspecto"].ToString(),
                        ComHistoricoDeEvaluacion = dr["ComHistoricoDeEvaluacion"].ToString(),
                        ComReporte = dr["ComReporte"].ToString(),
                        #endregion
                        #endregion
                        #region Administración
                        #region Banco
                        AdmBanco = dr["AdmBanco"].ToString(),
                        AdmDisponibilidad = dr["AdmDisponibilidad"].ToString(),
                        #endregion
                        #endregion
                        Activo = (bool)dr["activo"],
                        Usuario = dr["usuario"].ToString()
                    };
                    _usuarios.Add(_usuario);
                }
                return _usuarios;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}