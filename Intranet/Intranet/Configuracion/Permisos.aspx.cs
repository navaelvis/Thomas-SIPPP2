using Datos;
using Datos.General;
using Dominio.General;
using System;
using System.Drawing;
using System.Linq;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Configuracion_Permisos : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "General";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Permisos" });
        if (User.Identity.IsAuthenticated)
        {
            if (new string[] { "ZUPLA\\enava" }.Contains(User.Identity.Name))
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        for (int i = 0; i < 20; i++)
        {
            if (tblProducto.Rows.Count > i)
                //tblProducto.Rows[i].BackColor = System.Drawing.Color.FromArgb(225, 225, 225);
                tblProducto.Rows[i].BgColor = "#e1e1e1";
            if (tblPlanta.Rows.Count > i)
                tblPlanta.Rows[i].BackColor = System.Drawing.Color.FromArgb(225, 225, 225);
            if (tblPS.Rows.Count > i)
                tblPS.Rows[i].BackColor = System.Drawing.Color.FromArgb(225, 225, 225);
            if (tblPP.Rows.Count > i)
                tblPP.Rows[i].BackColor = System.Drawing.Color.FromArgb(225, 225, 225);
            if (tblPP2.Rows.Count > i)
                tblPP2.Rows[i].BackColor = System.Drawing.Color.FromArgb(225, 225, 225);
            if (tblCuotas.Rows.Count > i)
                tblCuotas.Rows[i].BgColor = "#e1e1e1";
            if (tblLogistica.Rows.Count > i)
                tblLogistica.Rows[i].BgColor = "#e1e1e1";
            if (tblProveedor.Rows.Count > i)
                tblProveedor.Rows[i].BgColor = "#e1e1e1";
            if (tblOrdenCompra.Rows.Count > i)
                tblOrdenCompra.Rows[i].BgColor = "#e1e1e1";
            if (tblEvaluaciones.Rows.Count > i)
                tblEvaluaciones.Rows[i].BgColor = "#e1e1e1";
            if (tblArticulo.Rows.Count > i)
                tblArticulo.Rows[i].BgColor = "#e1e1e1";
            if (tblAlmacen.Rows.Count > i)
                tblAlmacen.Rows[i].BgColor = "#e1e1e1";
            if (tblAjustes.Rows.Count > i)
                tblAjustes.Rows[i].BgColor = "#e1e1e1";
            if (tblCartonesBolsas.Rows.Count > i)
                tblCartonesBolsas.Rows[i].BgColor = "#e1e1e1";
            if (tblTransferencias.Rows.Count > i)
                tblTransferencias.Rows[i].BgColor = "#e1e1e1";
            if (tblSGC.Rows.Count > i)
                tblSGC.Rows[i].BgColor = "#e1e1e1";
            if (tblAccion.Rows.Count > i)
                tblAccion.Rows[i].BgColor = "#e1e1e1";
            if (tblAtributosDeCalidad.Rows.Count > i)
                tblAtributosDeCalidad.Rows[i].BgColor = "#e1e1e1";
            if (tblMateriaPrima.Rows.Count > i)
                tblMateriaPrima.Rows[i].BgColor = "#e1e1e1";
            if (tblAusenciasMtto.Rows.Count > i)
                tblAusenciasMtto.Rows[i].BgColor = "#e1e1e1";
            if (tblCobranza.Rows.Count > i)
                tblCobranza.Rows[i].BgColor = "#e1e1e1";
            if (tblAusenciasRRHH.Rows.Count > i)
                tblAusenciasRRHH.Rows[i].BgColor = "#e1e1e1";
            if (tblTrabajadorRRHH.Rows.Count > i)
                tblTrabajadorRRHH.Rows[i].BgColor = "#e1e1e1";
            if (tblEvaluacion.Rows.Count > i)
                tblEvaluacion.Rows[i].BgColor = "#e1e1e1";
            if (tblFormacion.Rows.Count > i)
                tblFormacion.Rows[i].BgColor = "#e1e1e1";
            if (tblProductoTerminado.Rows.Count > i)
                tblProductoTerminado.Rows[i].BgColor = "#e1e1e1";
            if (tblVenEvaluacion.Rows.Count > i)
                tblVenEvaluacion.Rows[i].BgColor = "#e1e1e1";
            if (tblBanco.Rows.Count > i)
                tblBanco.Rows[i].BgColor = "#e1e1e1";
            if (tblSolicitud.Rows.Count > i)
                tblSolicitud.Rows[i].BgColor = "#e1e1e1";
            i++;
        }

        lblInfo.Text = "";
    }

    protected void txtUserName_TextChanged(object sender, EventArgs e)
    {
        LimpiarControles();

        if (txtUserName.Text != "")
        {
            BuscarPermisosParaUsuario(txtUserName.Text);
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        genUsuario _usuario = txtUserName.ToolTip != "" ? MetodosUsuario.Buscar(txtUserName.ToolTip, conZupla) : new genUsuario();

        #region Administración
        _usuario.AdmBanco = (chkAdmBancoOpen.Checked ? "1" : "0") + (chkAdmBancoSave.Checked ? "1" : "0") + (chkAdmBancoDelete.Checked ? "1" : "0");
        _usuario.AdmDisponibilidad = (chkAdmDisponibilidadOpen.Checked ? "1" : "0") + (chkAdmDisponibilidadSave.Checked ? "1" : "0") + (chkAdmDisponibilidadDelete.Checked ? "1" : "0");
        #endregion
        #region Operaciones
        _usuario.TableroIndicadores = chkTableroIndicadoresPlantas.Checked ? "111" : "000";
        _usuario.OpeExistenciaInventario = chkOpeExistenciaInventario.Checked ? "111" : "000";
        _usuario.OpeAprobarProgramaDeProduccion = chkOpeAprobarProgramaDeProduccion.Checked ? "111" : "000";
        //// Producto
        _usuario.ProProducto = (chkProductoOpen.Checked ? "1" : "0") + (chkProductoSave.Checked ? "1" : "0") + (chkProductoDelete.Checked ? "1" : "0");
        _usuario.ProCategoria = (chkCategoriaOpen.Checked ? "1" : "0") + (chkCategoriaSave.Checked ? "1" : "0") + (chkCategoriaDelete.Checked ? "1" : "0");
        _usuario.ProTipoEmpaque = (chkTipoEmpaqueOpen.Checked ? "1" : "0") + (chkTipoEmpaqueSave.Checked ? "1" : "0") + (chkTipoEmpaqueDelete.Checked ? "1" : "0");

        //// Planta
        _usuario.ProPlanta = (chkPlantaOpen.Checked ? "1" : "0") + (chkPlantaSave.Checked ? "1" : "0") + (chkPlantaDelete.Checked ? "1" : "0");
        _usuario.ProMaquina = (chkMaquinaOpen.Checked ? "1" : "0") + (chkMaquinaSave.Checked ? "1" : "0") + (chkMaquinaDelete.Checked ? "1" : "0");
        _usuario.ProTurno = (chkTurnoOpen.Checked ? "1" : "0") + (chkTurnoSave.Checked ? "1" : "0") + (chkTurnoDelete.Checked ? "1" : "0");
        _usuario.ProRoles = (chkRolesOpen.Checked ? "1" : "0") + (chkRolesSave.Checked ? "1" : "0") + (chkRolesDelete.Checked ? "1" : "0");
        _usuario.ProMolde = (chkMoldeOpen.Checked ? "1" : "0") + (chkMoldeSave.Checked ? "1" : "0") + (chkMoldeDelete.Checked ? "1" : "0");
        _usuario.ProLaminadora = (chkMoldeOpen.Checked ? "1" : "0") + (chkMoldeSave.Checked ? "1" : "0") + (chkMoldeDelete.Checked ? "1" : "0");
        _usuario.ProCausaParada = (chkCausasOpen.Checked ? "1" : "0") + (chkCausasSave.Checked ? "1" : "0") + (chkCausasDelete.Checked ? "1" : "0");
        _usuario.ProGrupoCausaParada = (chkGrupoCausasOpen.Checked ? "1" : "0") + (chkGrupoCausasSave.Checked ? "1" : "0") + (chkGrupoCausasDelete.Checked ? "1" : "0");
        _usuario.ProTipoAusencia = (chkTipoAusenciaOpen.Checked ? "1" : "0") + (chkTipoAusenciaSave.Checked ? "1" : "0") + (chkTipoAusenciaDelete.Checked ? "1" : "0");
        _usuario.ProMateriaPrima = (chkMateriaPrimaOpen.Checked ? "1" : "0") + (chkMateriaPrimaSave.Checked ? "1" : "0") + (chkMateriaPrimaDelete.Checked ? "1" : "0");
        _usuario.ProArticuloPlanta = (chkArticuloPlantaOpen.Checked ? "1" : "0") + (chkArticuloPlantaSave.Checked ? "1" : "0") + (chkArticuloPlantaDelete.Checked ? "1" : "0");
        //// PS
        _usuario.ProduccionPS = (chkProduccionPSOpen.Checked ? "1" : "0") + (chkProduccionPSSave.Checked ? "1" : "0") + (chkProduccionPSDelete.Checked ? "1" : "0");
        _usuario.ProgramaPS = (chkProgramaPSOpen.Checked ? "1" : "0") + (chkProgramaPSSave.Checked ? "1" : "0") + (chkProgramaPSDelete.Checked ? "1" : "0");
        _usuario.ConsultaPS = (chkConsultaPSOpen.Checked ? "1" : "0") + (chkConsultaPSSave.Checked ? "1" : "0") + (chkConsultaPSDelete.Checked ? "1" : "0");
        _usuario.ReportesPS = (chkReportesPSOpen.Checked ? "1" : "0") + (chkReportesPSSave.Checked ? "1" : "0") + (chkReportesPSDelete.Checked ? "1" : "0");
        _usuario.LaminacionPS = (chkLaminacionPSOpen.Checked ? "1" : "0") + (chkLaminacionPSSave.Checked ? "1" : "0") + (chkLaminacionPSDelete.Checked ? "1" : "0");
        _usuario.AusenciasPS = (chkAusenciasPSOpen.Checked ? "1" : "0") + (chkAusenciasPSSave.Checked ? "1" : "0") + (chkAusenciasPSDelete.Checked ? "1" : "0");

        //// PP
        _usuario.ProduccionPP = (chkProduccionPPOpen.Checked ? "1" : "0") + (chkProduccionPPSave.Checked ? "1" : "0") + (chkProduccionPPDelete.Checked ? "1" : "0");
        _usuario.ProgramaPP = (chkProgramaPPOpen.Checked ? "1" : "0") + (chkProgramaPPSave.Checked ? "1" : "0") + (chkProgramaPPDelete.Checked ? "1" : "0");
        _usuario.ConsultaPP = (chkConsultaPPOpen.Checked ? "1" : "0") + (chkConsultaPPSave.Checked ? "1" : "0") + (chkConsultaPPDelete.Checked ? "1" : "0");
        _usuario.ReportesPP = (chkReportesPPOpen.Checked ? "1" : "0") + (chkReportesPPSave.Checked ? "1" : "0") + (chkReportesPPDelete.Checked ? "1" : "0");
        _usuario.LaminacionPP = (chkLaminacionPPOpen.Checked ? "1" : "0") + (chkLaminacionPPSave.Checked ? "1" : "0") + (chkLaminacionPPDelete.Checked ? "1" : "0");
        _usuario.AusenciasPP = (chkAusenciasPPOpen.Checked ? "1" : "0") + (chkAusenciasPPSave.Checked ? "1" : "0") + (chkAusenciasPPDelete.Checked ? "1" : "0");

        //// PP2
        _usuario.ProduccionPP2 = (chkProduccionPP2Open.Checked ? "1" : "0") + (chkProduccionPP2Save.Checked ? "1" : "0") + (chkProduccionPP2Delete.Checked ? "1" : "0");
        _usuario.ProgramaPP2 = (chkProgramaPP2Open.Checked ? "1" : "0") + (chkProgramaPP2Save.Checked ? "1" : "0") + (chkProgramaPP2Delete.Checked ? "1" : "0");
        _usuario.AusenciasPP2 = (chkAusenciasPP2Open.Checked ? "1" : "0") + (chkAusenciasPP2Save.Checked ? "1" : "0") + (chkAusenciasPP2Delete.Checked ? "1" : "0");
        _usuario.ConsultaPP2 = (chkConsultaPP2Open.Checked ? "1" : "0") + (chkConsultaPP2Save.Checked ? "1" : "0") + (chkConsultaPP2Delete.Checked ? "1" : "0");
        _usuario.ReportesPP2 = (chkReportesPP2Open.Checked ? "1" : "0") + (chkReportesPP2Save.Checked ? "1" : "0") + (chkReportesPP2Delete.Checked ? "1" : "0");
        #endregion
        #region Mercadeo
        //// Cuotas
        _usuario.MttoCuotas = (chkMttoCuotasOpen.Checked ? "1" : "0") + (chkMttoCuotasSave.Checked ? "1" : "0") + (chkMttoCuotasDelete.Checked ? "1" : "0");
        _usuario.ResultadosRutas = (chkResultadosRutasOpen.Checked ? "1" : "0") + (chkResultadosRutasSave.Checked ? "1" : "0") + (chkResultadosRutasDelete.Checked ? "1" : "0");
        _usuario.VenUsuarioRuta = (chkUsuarioRutasOpen.Checked ? "1" : "0") + (chkUsuarioRutasSave.Checked ? "1" : "0") + (chkUsuarioRutasDelete.Checked ? "1" : "0");

        //// Logistica y despacho
        _usuario.EfectividadOperaciones = (chkEfectividadOperacionesOpen.Checked ? "1" : "0") + (chkEfectividadOperacionesSave.Checked ? "1" : "0") + (chkEfectividadOperacionesDelete.Checked ? "1" : "0");

        //// Cobranza
        _usuario.VenCobranza = (chkVenCobranzaOpen.Checked ? "1" : "0") + (chkVenCobranzaSave.Checked ? "1" : "0") + (chkVenCobranzaDelete.Checked ? "1" : "0");
        _usuario.VenAvisoDeCobro = (chkVenAvisoDeCobroOpen.Checked ? "1" : "0") + (chkVenAvisoDeCobroSave.Checked ? "1" : "0") + (chkVenAvisoDeCobroDelete.Checked ? "1" : "0");

        //// VenEvaluacion
        _usuario.VenAspecto = (chkVenAspectoOpen.Checked ? "1" : "0") + (chkVenAspectoSave.Checked ? "1" : "0") + (chkVenAspectoDelete.Checked ? "1" : "0");
        _usuario.VenEvaluacionClienteTransportista = (chkVenEvaluacionClienteTransportistaOpen.Checked ? "1" : "0") + (chkVenEvaluacionClienteTransportistaSave.Checked ? "1" : "0") + (chkVenEvaluacionClienteTransportistaDelete.Checked ? "1" : "0");
        _usuario.VenTrasnporte = (chkVenTransporteOpen.Checked ? "1" : "0") + (chkVenTransporteSave.Checked ? "1" : "0") + (chkVenTransporteDelete.Checked ? "1" : "0");

        #endregion
        #region Compra
        //// Proveedor
        _usuario.ComProveedor = (chkComProveedorOpen.Checked ? "1" : "0") + (chkComProveedorSave.Checked ? "1" : "0") + (chkComProveedorDelete.Checked ? "1" : "0");
        _usuario.ComTipoProveedor = (chkComTipoProveedorOpen.Checked ? "1" : "0") + (chkComTipoProveedorSave.Checked ? "1" : "0") + (chkComTipoProveedorDelete.Checked ? "1" : "0");
        _usuario.ComGrupoProveedor = (chkComGrupoProveedorOpen.Checked ? "1" : "0") + (chkComGrupoProveedorSave.Checked ? "1" : "0") + (chkComGrupoProveedorDelete.Checked ? "1" : "0");
        _usuario.ComRequisito = (chkComRequisitoOpen.Checked ? "1" : "0") + (chkComRequisitoSave.Checked ? "1" : "0") + (chkComRequisitoDelete.Checked ? "1" : "0");
        _usuario.ComEvaluaciones = (chkComEvaluacionesOpen.Checked ? "1" : "0") + (chkComEvaluacionesSave.Checked ? "1" : "0") + (chkComEvaluacionesDelete.Checked ? "1" : "0");

        //// OrdenCompra
        _usuario.ComOrdenCompra = (chkComOrdenCompraOpen.Checked ? "1" : "0") + (chkComOrdenCompraSave.Checked ? "1" : "0") + (chkComOrdenCompraDelete.Checked ? "1" : "0");
        _usuario.ComAprobarOrdenCompra = (chkComAprobarOrdenCompraOpen.Checked ? "1" : "0") + (chkComAprobarOrdenCompraSave.Checked ? "1" : "0") + (chkComAprobarOrdenCompraDelete.Checked ? "1" : "0");
        _usuario.ComEliminarOrdenCompra = (chkComEliminarOrdenCompraOpen.Checked ? "1" : "0") + (chkComEliminarOrdenCompraSave.Checked ? "1" : "0") + (chkComEliminarOrdenCompraDelete.Checked ? "1" : "0");
        _usuario.ComCondicionPago = (chkComCondicionPagoOpen.Checked ? "1" : "0") + (chkComCondicionPagoSave.Checked ? "1" : "0") + (chkComCondicionPagoDelete.Checked ? "1" : "0");
        _usuario.ComRecepcion = (chkComRecepcionOpen.Checked ? "1" : "0") + (chkComRecepcionSave.Checked ? "1" : "0") + (chkComRecepcionDelete.Checked ? "1" : "0");
        _usuario.ComRequisicionDeCompra = (chkComRequisicionDeCompraDelete.Checked ? "1" : "0") + (chkComRequisicionDeCompraSave.Checked ? "1" : "0") + (chkComRequisicionDeCompraDelete.Checked ? "1" : "0");

        //// Evaluaciones
        _usuario.ComAspecto = (chkComAspectoOpen.Checked ? "1" : "0") + (chkComAspectoSave.Checked ? "1" : "0") + (chkComAspectoDelete.Checked ? "1" : "0");
        _usuario.ComHistoricoDeEvaluacion = (chkComHistoricoDeEvaluacionOpen.Checked ? "1" : "0") + (chkComHistoricoDeEvaluacionSave.Checked ? "1" : "0") + (chkComHistoricoDeEvaluacionDelete.Checked ? "1" : "0");
        _usuario.ComReporte = (chkComReporteOpen.Checked ? "1" : "0") + (chkComReporteSave.Checked ? "1" : "0") + (chkComReporteDelete.Checked ? "1" : "0");
        #endregion
        #region Inventario
        //// Articulo
        _usuario.InvArticulo = (chkInvArticuloOpen.Checked ? "1" : "0") + (chkInvArticuloSave.Checked ? "1" : "0") + (chkInvArticuloDelete.Checked ? "1" : "0");
        _usuario.InvUnidadMedida = (chkInvUnidadMedidaOpen.Checked ? "1" : "0") + (chkInvUnidadMedidaSave.Checked ? "1" : "0") + (chkInvUnidadMedidaDelete.Checked ? "1" : "0");
        //// Almacen
        _usuario.InvAlmacen = (chkInvAlmacenOpen.Checked ? "1" : "0") + (chkInvAlmacenSave.Checked ? "1" : "0") + (chkInvAlmacenDelete.Checked ? "1" : "0");
        _usuario.InvTipoAlmacen = (chkInvTipoAlmacenOpen.Checked ? "1" : "0") + (chkInvTipoAlmacenSave.Checked ? "1" : "0") + (chkInvTipoAlmacenDelete.Checked ? "1" : "0");
        _usuario.InvMovimiento = (chkInvMovimientoOpen.Checked ? "1" : "0") + (chkInvMovimientoSave.Checked ? "1" : "0") + (chkInvMovimientoDelete.Checked ? "1" : "0");
        _usuario.InvTipoMovimiento = (chkInvTipoMovimientoOpen.Checked ? "1" : "0") + (chkInvTipoMovimientoSave.Checked ? "1" : "0") + (chkInvTipoMovimientoDelete.Checked ? "1" : "0");
        //// Transferencias
        _usuario.InvTransferencia = (chkInvTransferenciaOpen.Checked ? "1" : "0") + (chkInvTransferenciaSave.Checked ? "1" : "0") + (chkInvTransferenciaDelete.Checked ? "1" : "0");
        _usuario.InvAprobarTransferencia = (chkInvAprobarTransferenciaOpen.Checked ? "1" : "0") + (chkInvAprobarTransferenciaSave.Checked ? "1" : "0") + (chkInvAprobarTransferenciaDelete.Checked ? "1" : "0");
        //// Ajustes
        _usuario.InvAjuste = (chkInvAjusteOpen.Checked ? "1" : "0") + (chkInvAjusteSave.Checked ? "1" : "0") + (chkInvAjusteDelete.Checked ? "1" : "0");
        _usuario.InvAprobarAjuste = (chkInvAprobarAjusteOpen.Checked ? "1" : "0") + (chkInvAprobarAjusteSave.Checked ? "1" : "0") + (chkInvAprobarAjusteDelete.Checked ? "1" : "0");
        //// Cartones y bolsas
        _usuario.InvProductoCartonBolsa = (chkInvProductoCartonBolsaOpen.Checked ? "1" : "0") + (chkInvProductoCartonBolsaSave.Checked ? "1" : "0") + (chkInvProductoCartonBolsaDelete.Checked ? "1" : "0");
        _usuario.InvRequisicion = (chkInvRequisicionOpen.Checked ? "1" : "0") + (chkInvRequisicionSave.Checked ? "1" : "0") + (chkInvRequisicionDelete.Checked ? "1" : "0");
        _usuario.InvExistencia = (chkInvExistenciaOpen.Checked ? "1" : "0") + (chkInvExistenciaSave.Checked ? "1" : "0") + (chkInvExistenciaDelete.Checked ? "1" : "0");
        //// Materia prima
        _usuario.InvArticuloTipoMateriaPrima = (chkInvArticuloTipoMateriaPrimaOpen.Checked ? "1" : "0") + (chkInvArticuloTipoMateriaPrimaSave.Checked ? "1" : "0") + (chkInvArticuloTipoMateriaPrimaDelete.Checked ? "1" : "0");
        _usuario.InvMateriaPrimaRequisicion = (chkInvMateriaPrimaRequisicionOpen.Checked ? "1" : "0") + (chkInvMateriaPrimaRequisicionSave.Checked ? "1" : "0") + (chkInvMateriaPrimaRequisicionDelete.Checked ? "1" : "0");
        _usuario.InvMateriaPrimaTraslados = (chkInvMateriaPrimaTrasladosOpen.Checked ? "1" : "0") + (chkInvMateriaPrimaTrasladosSave.Checked ? "1" : "0") + (chkInvMateriaPrimaTrasladosDelete.Checked ? "1" : "0");
        _usuario.InvMateriaPrimaRecepcion = (chkInvMateriaPrimaRecepcionOpen.Checked ? "1" : "0") + (chkInvMateriaPrimaRecepcionSave.Checked ? "1" : "0") + (chkInvMateriaPrimaRecepcionDelete.Checked ? "1" : "0");
        //// Producto terminado
        _usuario.InvProductoTerminadoEstructura = (chkInvProductoTerminadoEstructuraOpen.Checked ? "1" : "0") + (chkInvProductoTerminadoEstructuraSave.Checked ? "1" : "0") + (chkInvProductoTerminadoEstructuraDelete.Checked ? "1" : "0");
        _usuario.InvProductoTerminadoMovimiento = (chkInvProductoTerminadoMovimientoOpen.Checked ? "1" : "0") + (chkInvProductoTerminadoMovimientoSave.Checked ? "1" : "0") + (chkInvProductoTerminadoMovimientoDelete.Checked ? "1" : "0");
        _usuario.InvProductoTerminadoExistencia = (chkInvProductoTerminadoExistenciaOpen.Checked ? "1" : "0") + (chkInvProductoTerminadoExistenciaSave.Checked ? "1" : "0") + (chkInvProductoTerminadoExistenciaDelete.Checked ? "1" : "0");
        #endregion
        #region SHAyCalidad
        //// SGC
        _usuario.SGC = (chkSGCOpen.Checked ? "1" : "0") + (chkSGCSave.Checked ? "1" : "0") + (chkSGCDelete.Checked ? "1" : "0");
        _usuario.SgcEstadoAccion = (chkSGCEstadoAccionOpen.Checked ? "1" : "0") + (chkSGCEstadoAccionSave.Checked ? "1" : "0") + (chkSGCEstadoAccionDelete.Checked ? "1" : "0");
        _usuario.SgcTipoAccion = (chkSGCTipoAccionOpen.Checked ? "1" : "0") + (chkSGCTipoAccionSave.Checked ? "1" : "0") + (chkSGCTipoAccionDelete.Checked ? "1" : "0");
        _usuario.SgcProceso = (chkSGCProcesoOpen.Checked ? "1" : "0") + (chkSGCProcesoSave.Checked ? "1" : "0") + (chkSGCProcesoDelete.Checked ? "1" : "0");
        _usuario.SgcViaDeteccion = (chkSGCViaDeteccionOpen.Checked ? "1" : "0") + (chkSGCViaDeteccionSave.Checked ? "1" : "0") + (chkSGCViaDeteccionDelete.Checked ? "1" : "0");
        _usuario.SgcAreaImpacto = (chkSGCAreaImpactoOpen.Checked ? "1" : "0") + (chkSGCAreaImpactoSave.Checked ? "1" : "0") + (chkSGCAreaImpactoDelete.Checked ? "1" : "0");
        _usuario.SgcTipoProductoNoConforme = (chkSGCTipoPNCOpen.Checked ? "1" : "0") + (chkSGCTipoPNCSave.Checked ? "1" : "0") + (chkSGCTipoPNCDelete.Checked ? "1" : "0");
        _usuario.SgcUsuarioProceso = (chkSGCUsuarioProcesoOpen.Checked ? "1" : "0") + (chkSGCUsuarioProcesoSave.Checked ? "1" : "0") + (chkSGCUsuarioProcesoDelete.Checked ? "1" : "0");
        _usuario.SgcIndicador = (chkSGCIndicadorOpen.Checked ? "1" : "0") + (chkSGCIndicadorSave.Checked ? "1" : "0") + (chkSGCIndicadorDelete.Checked ? "1" : "0");
        //// Acción
        _usuario.SgcAccion = (chkSGCAccionOpen.Checked ? "1" : "0") + (chkSGCAccionSave.Checked ? "1" : "0") + (chkSGCAccionDelete.Checked ? "1" : "0");
        _usuario.SgcSeguimientoAccion = (chkSGCSeguimientoAccionOpen.Checked ? "1" : "0") + (chkSGCSeguimientoAccionSave.Checked ? "1" : "0") + (chkSGCSeguimientoAccionDelete.Checked ? "1" : "0");
        _usuario.SgcCerrarAccion = (chkSGCCerrarAccionOpen.Checked ? "1" : "0") + (chkSGCCerrarAccionSave.Checked ? "1" : "0") + (chkSGCCerrarAccionDelete.Checked ? "1" : "0");
        _usuario.SgcAvanceAccion = (chkSGCAvanceAccionOpen.Checked ? "1" : "0") + (chkSGCAvanceAccionSave.Checked ? "1" : "0") + (chkSGCAvanceAccionDelete.Checked ? "1" : "0");
        _usuario.SgcAccionesParaComite = (chkSGCAccionesParaComiteOpen.Checked ? "1" : "0") + (chkSGCAccionesParaComiteSave.Checked ? "1" : "0") + (chkSGCAccionesParaComiteDelete.Checked ? "1" : "0");
        //// Atributos de Calidad
        _usuario.SgcAtributosDeCalidad = (chkSGCAtributosDeCalidadOpen.Checked ? "1" : "0") + (chkSGCAtributosDeCalidadSave.Checked ? "1" : "0") + (chkSGCAtributosDeCalidadDelete.Checked ? "1" : "0");
        _usuario.SgcAnalisisDeAtributos = (chkSGCAnalisisDeAtributosOpen.Checked ? "1" : "0") + (chkSGCAnalisisDeAtributosSave.Checked ? "1" : "0") + (chkSGCAnalisisDeAtributosDelete.Checked ? "1" : "0");
        #endregion
        #region Mantenimiento
        //// Ausencias
        _usuario.ManAusencias = (chkAusenciasMttoOpen.Checked ? "1" : "0") + (chkAusenciasMttoSave.Checked ? "1" : "0") + (chkAusenciasMttoDelete.Checked ? "1" : "0");
        #endregion
        #region RRHH
        //// Ausencias
        _usuario.RRHHAusencia = (chkAusenciasRRHHOpen.Checked ? "1" : "0") + (chkAusenciasRRHHSave.Checked ? "1" : "0") + (chkAusenciasRRHHDelete.Checked ? "1" : "0");
        _usuario.RRHHReporte = (chkRRHHReporteOpen.Checked ? "1" : "0") + (chkRRHHReporteSave.Checked ? "1" : "0") + (chkRRHHReporteDelete.Checked ? "1" : "0");
        _usuario.RRHHHorasNocturnas = (chkRRHHHorasNocturnasOpen.Checked ? "1" : "0") + (chkRRHHHorasNocturnasSave.Checked ? "1" : "0") + (chkRRHHHorasNocturnasDelete.Checked ? "1" : "0");
        //// Trabajadors
        _usuario.RRHHTrabajador = (chkTrabajadorRRHHOpen.Checked ? "1" : "0") + (chkTrabajadorRRHHSave.Checked ? "1" : "0") + (chkTrabajadorRRHHDelete.Checked ? "1" : "0");
        _usuario.RRHHAsignarHorario = (chkRRHHAsignarHorarioOpen.Checked ? "1" : "0") + (chkRRHHAsignarHorarioSave.Checked ? "1" : "0") + (chkRRHHAsignarHorarioDelete.Checked ? "1" : "0");
        //// Evaluacion
        _usuario.RRHHEvaluacion = (chkRRHHEvaluacionOpen.Checked ? "1" : "0") + (chkRRHHEvaluacionSave.Checked ? "1" : "0") + (chkRRHHEvaluacionDelete.Checked ? "1" : "0");
        _usuario.RRHHNivel = (chkRRHHNivelOpen.Checked ? "1" : "0") + (chkRRHHNivelSave.Checked ? "1" : "0") + (chkRRHHNivelDelete.Checked ? "1" : "0");
        _usuario.RRHHFactor = (chkRRHHFactorOpen.Checked ? "1" : "0") + (chkRRHHFactorSave.Checked ? "1" : "0") + (chkRRHHFactorDelete.Checked ? "1" : "0");
        _usuario.RRHHPeriodo = (chkRRHHPeriodoOpen.Checked ? "1" : "0") + (chkRRHHPeriodoSave.Checked ? "1" : "0") + (chkRRHHPeriodoDelete.Checked ? "1" : "0");
        _usuario.RRHHRango = (chkRRHHRangoOpen.Checked ? "1" : "0") + (chkRRHHRangoSave.Checked ? "1" : "0") + (chkRRHHRangoDelete.Checked ? "1" : "0");
        _usuario.RRHHCargo = (chkRRHHCargoOpen.Checked ? "1" : "0") + (chkRRHHCargoSave.Checked ? "1" : "0") + (chkRRHHCargoDelete.Checked ? "1" : "0");
        _usuario.RRHHMatrizIdeal = (chkRRHHMatrizIdealOpen.Checked ? "1" : "0") + (chkRRHHMatrizIdealSave.Checked ? "1" : "0") + (chkRRHHMatrizIdealDelete.Checked ? "1" : "0");
        //// Formacion
        _usuario.RRHHFormacion = (chkRRHHFormacionOpen.Checked ? "1" : "0") + (chkRRHHFormacionSave.Checked ? "1" : "0") + (chkRRHHFormacionDelete.Checked ? "1" : "0");
        _usuario.RRHHFormacionConfiguracion = (chkRRHHFormacionConfiguracionOpen.Checked ? "1" : "0") + (chkRRHHFormacionConfiguracionSave.Checked ? "1" : "0") + (chkRRHHFormacionConfiguracionDelete.Checked ? "1" : "0");
        #endregion
        #region Sistemas
        _usuario.SisSolicitud = (chkSisSolicitudOpen.Checked ? "1" : "0") + (chkSisSolicitudSave.Checked ? "1" : "0") + (chkSisSolicitudDelete.Checked ? "1" : "0");
        _usuario.SisRevisionDeSolicitud = (chkSisRevisionDeSolicitudOpen.Checked ? "1" : "0") + (chkSisRevisionDeSolicitudSave.Checked ? "1" : "0") + (chkSisRevisionDeSolicitudDelete.Checked ? "1" : "0");
        #endregion
        if (txtUserName.ToolTip == "")
        {
            _usuario.UserName = txtUserName.Text;
            _usuario.Nombre = txtNombre.Text;
            _usuario.Activo = chkActivo.Checked;
            _usuario.Email = txtCorreoElectrónico.Text;

            if (MetodosUsuario.Insertar(_usuario, conZupla))
            {
                Session.Add("genUsuario", _usuario);

                lblInfo.Text = "Registro ingresado con éxito.";
                lblInfo.ForeColor = Color.Green;
            }
        }
        else
        {
            _usuario.Nombre = txtNombre.Text;
            _usuario.Activo = chkActivo.Checked;
            _usuario.Email = txtCorreoElectrónico.Text;

            if (MetodosUsuario.Actualizar(_usuario, conZupla))
            {
                lblInfo.Text = "Registro actualizado con éxito.";
                lblInfo.ForeColor = Color.Green;
            }
        }
    }

    private void BuscarPermisosParaUsuario(string pUserName)
    {
        genUsuario _usuario = MetodosUsuario.Buscar(pUserName, conZupla);
        if (_usuario != null)
        {
            txtUserName.ToolTip = _usuario.UserName;
            txtNombre.Text = _usuario.Nombre;
            chkActivo.Checked = _usuario.Activo;
            txtCorreoElectrónico.Text = _usuario.Email;

            #region Administración
            #region Banco
            if (_usuario.AdmBanco != "")
            {
                chkAdmBancoOpen.Checked = _usuario.AdmBanco.Substring(0, 1) == "1" ? true : false;
                chkAdmBancoSave.Checked = _usuario.AdmBanco.Substring(1, 1) == "1" ? true : false;
                chkAdmBancoDelete.Checked = _usuario.AdmBanco.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region Disponibilidad
            if (_usuario.AdmDisponibilidad != "")
            {
                chkAdmDisponibilidadOpen.Checked = _usuario.AdmDisponibilidad.Substring(0, 1) == "1" ? true : false;
                chkAdmDisponibilidadSave.Checked = _usuario.AdmDisponibilidad.Substring(1, 1) == "1" ? true : false;
                chkAdmDisponibilidadDelete.Checked = _usuario.AdmDisponibilidad.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #endregion
            #region Operaciones
            chkTableroIndicadoresPlantas.Checked = _usuario.TableroIndicadores == "111" ? true : false;
            chkOpeExistenciaInventario.Checked = _usuario.OpeExistenciaInventario == "111" ? true : false;
            chkOpeAprobarProgramaDeProduccion.Checked = _usuario.OpeAprobarProgramaDeProduccion == "111" ? true : false;
            #region Producto
            if (_usuario.ProProducto != "")
            {
                chkProductoOpen.Checked = _usuario.ProProducto.Substring(0, 1) == "1" ? true : false;
                chkProductoSave.Checked = _usuario.ProProducto.Substring(1, 1) == "1" ? true : false;
                chkProductoDelete.Checked = _usuario.ProProducto.Substring(2, 1) == "1" ? true : false;
            }
            if(_usuario.ProCategoria != "")
            {
                chkCategoriaOpen.Checked = _usuario.ProCategoria.Substring(0, 1) == "1" ? true : false;
                chkCategoriaSave.Checked = _usuario.ProCategoria.Substring(1, 1) == "1" ? true : false;
                chkCategoriaDelete.Checked = _usuario.ProCategoria.Substring(2, 1) == "1" ? true : false;
            }
            if(_usuario.ProTipoEmpaque != "")
            {
                chkTipoEmpaqueOpen.Checked = _usuario.ProTipoEmpaque.Substring(0, 1) == "1" ? true : false;
                chkTipoEmpaqueSave.Checked = _usuario.ProTipoEmpaque.Substring(1, 1) == "1" ? true : false;
                chkTipoEmpaqueDelete.Checked = _usuario.ProTipoEmpaque.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region Planta
            if (_usuario.ProPlanta != "")
            {
                chkPlantaOpen.Checked = _usuario.ProPlanta.Substring(0, 1) == "1" ? true : false;
                chkPlantaSave.Checked = _usuario.ProPlanta.Substring(1, 1) == "1" ? true : false;
                chkPlantaDelete.Checked = _usuario.ProPlanta.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ProMaquina != "")
            {
                chkMaquinaOpen.Checked = _usuario.ProMaquina.Substring(0, 1) == "1" ? true : false;
                chkMaquinaSave.Checked = _usuario.ProMaquina.Substring(1, 1) == "1" ? true : false;
                chkMaquinaDelete.Checked = _usuario.ProMaquina.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ProTurno != "")
            {
                chkTurnoOpen.Checked = _usuario.ProTurno.Substring(0, 1) == "1" ? true : false;
                chkTurnoSave.Checked = _usuario.ProTurno.Substring(1, 1) == "1" ? true : false;
                chkTurnoDelete.Checked = _usuario.ProTurno.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ProRoles != "")
            {
                chkRolesOpen.Checked = _usuario.ProRoles.Substring(0, 1) == "1" ? true : false;
                chkRolesSave.Checked = _usuario.ProRoles.Substring(1, 1) == "1" ? true : false;
                chkRolesDelete.Checked = _usuario.ProRoles.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ProMolde != "")
            {
                chkMoldeOpen.Checked = _usuario.ProMolde.Substring(0, 1) == "1" ? true : false;
                chkMoldeSave.Checked = _usuario.ProMolde.Substring(1, 1) == "1" ? true : false;
                chkMoldeDelete.Checked = _usuario.ProMolde.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ProLaminadora != "")
            {
                chkLaminadoraOpen.Checked = _usuario.ProLaminadora.Substring(0, 1) == "1" ? true : false;
                chkLaminadoraSave.Checked = _usuario.ProLaminadora.Substring(1, 1) == "1" ? true : false;
                chkLaminadoraDelete.Checked = _usuario.ProLaminadora.Substring(2, 1) == "1" ? true : false; ;
            }
            if (_usuario.ProCausaParada != "")
            {
                chkCausasOpen.Checked = _usuario.ProCausaParada.Substring(0, 1) == "1" ? true : false;
                chkCausasSave.Checked = _usuario.ProCausaParada.Substring(1, 1) == "1" ? true : false;
                chkCausasDelete.Checked = _usuario.ProCausaParada.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ProGrupoCausaParada != "")
            {
                chkGrupoCausasOpen.Checked = _usuario.ProGrupoCausaParada.Substring(0, 1) == "1" ? true : false;
                chkGrupoCausasSave.Checked = _usuario.ProGrupoCausaParada.Substring(1, 1) == "1" ? true : false;
                chkGrupoCausasDelete.Checked = _usuario.ProGrupoCausaParada.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ProTipoAusencia != "")
            {
                chkTipoAusenciaOpen.Checked = _usuario.ProTipoAusencia.Substring(0, 1) == "1" ? true : false;
                chkTipoAusenciaSave.Checked = _usuario.ProTipoAusencia.Substring(1, 1) == "1" ? true : false;
                chkTipoAusenciaDelete.Checked = _usuario.ProTipoAusencia.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ProMateriaPrima != "")
            {
                chkMateriaPrimaOpen.Checked = _usuario.ProMateriaPrima.Substring(0, 1) == "1" ? true : false;
                chkMateriaPrimaSave.Checked = _usuario.ProMateriaPrima.Substring(1, 1) == "1" ? true : false;
                chkMateriaPrimaDelete.Checked = _usuario.ProMateriaPrima.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ProArticuloPlanta != "")
            {
                chkArticuloPlantaOpen.Checked = _usuario.ProArticuloPlanta.Substring(0, 1) == "1" ? true : false;
                chkArticuloPlantaSave.Checked = _usuario.ProArticuloPlanta.Substring(1, 1) == "1" ? true : false;
                chkArticuloPlantaDelete.Checked = _usuario.ProArticuloPlanta.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region PS
            if (_usuario.ProduccionPS != "")
            {
                chkProduccionPSOpen.Checked = _usuario.ProduccionPS.Substring(0, 1) == "1" ? true : false;
                chkProduccionPSSave.Checked = _usuario.ProduccionPS.Substring(1, 1) == "1" ? true : false;
                chkProduccionPSDelete.Checked = _usuario.ProduccionPS.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ProgramaPS != "")
            {
                chkProgramaPSOpen.Checked = _usuario.ProgramaPS.Substring(0, 1) == "1" ? true : false;
                chkProgramaPSSave.Checked = _usuario.ProgramaPS.Substring(1, 1) == "1" ? true : false;
                chkProgramaPSDelete.Checked = _usuario.ProgramaPS.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ConsultaPS != "")
            {
                chkConsultaPSOpen.Checked = _usuario.ConsultaPS.Substring(0, 1) == "1" ? true : false;
                chkConsultaPSSave.Checked = _usuario.ConsultaPS.Substring(1, 1) == "1" ? true : false;
                chkConsultaPSDelete.Checked = _usuario.ConsultaPS.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ReportesPS != "")
            {
                chkReportesPSOpen.Checked = _usuario.ReportesPS.Substring(0, 1) == "1" ? true : false;
                chkReportesPSSave.Checked = _usuario.ReportesPS.Substring(1, 1) == "1" ? true : false;
                chkReportesPSDelete.Checked = _usuario.ReportesPS.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.LaminacionPS != "")
            {
                chkLaminacionPSOpen.Checked = _usuario.LaminacionPS.Substring(0, 1) == "1" ? true : false;
                chkLaminacionPSSave.Checked = _usuario.LaminacionPS.Substring(1, 1) == "1" ? true : false;
                chkLaminacionPSDelete.Checked = _usuario.LaminacionPS.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.AusenciasPS != "")
            {
                chkAusenciasPSOpen.Checked = _usuario.AusenciasPS.Substring(0, 1) == "1" ? true : false;
                chkAusenciasPSSave.Checked = _usuario.AusenciasPS.Substring(1, 1) == "1" ? true : false;
                chkAusenciasPSDelete.Checked = _usuario.AusenciasPS.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region PP
            if (_usuario.ProduccionPP != "")
            {
                chkProduccionPPOpen.Checked = _usuario.ProduccionPP.Substring(0, 1) == "1" ? true : false;
                chkProduccionPPSave.Checked = _usuario.ProduccionPP.Substring(1, 1) == "1" ? true : false;
                chkProduccionPPDelete.Checked = _usuario.ProduccionPP.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ProgramaPP != "")
            {
                chkProgramaPPOpen.Checked = _usuario.ProgramaPP.Substring(0, 1) == "1" ? true : false;
                chkProgramaPPSave.Checked = _usuario.ProgramaPP.Substring(1, 1) == "1" ? true : false;
                chkProgramaPPDelete.Checked = _usuario.ProgramaPP.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ConsultaPP != "")
            {
                chkConsultaPPOpen.Checked = _usuario.ConsultaPP.Substring(0, 1) == "1" ? true : false;
                chkConsultaPPSave.Checked = _usuario.ConsultaPP.Substring(1, 1) == "1" ? true : false;
                chkConsultaPPDelete.Checked = _usuario.ConsultaPP.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ReportesPP != "")
            {
                chkReportesPPOpen.Checked = _usuario.ReportesPP.Substring(0, 1) == "1" ? true : false;
                chkReportesPPSave.Checked = _usuario.ReportesPP.Substring(1, 1) == "1" ? true : false;
                chkReportesPPDelete.Checked = _usuario.ReportesPP.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.LaminacionPP != "")
            {
                chkLaminacionPPOpen.Checked = _usuario.LaminacionPP.Substring(0, 1) == "1" ? true : false;
                chkLaminacionPPSave.Checked = _usuario.LaminacionPP.Substring(1, 1) == "1" ? true : false;
                chkLaminacionPPDelete.Checked = _usuario.LaminacionPP.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.AusenciasPP != "")
            {
                chkAusenciasPPOpen.Checked = _usuario.AusenciasPP.Substring(0, 1) == "1" ? true : false;
                chkAusenciasPPSave.Checked = _usuario.AusenciasPP.Substring(1, 1) == "1" ? true : false;
                chkAusenciasPPDelete.Checked = _usuario.AusenciasPP.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region PP2
            if (_usuario.ProduccionPP2 != "")
            {
                chkProduccionPP2Open.Checked = _usuario.ProduccionPP2.Substring(0, 1) == "1" ? true : false;
                chkProduccionPP2Save.Checked = _usuario.ProduccionPP2.Substring(1, 1) == "1" ? true : false;
                chkProduccionPP2Delete.Checked = _usuario.ProduccionPP2.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ProgramaPP2 != "")
            {
                chkProgramaPP2Open.Checked = _usuario.ProgramaPP2.Substring(0, 1) == "1" ? true : false;
                chkProgramaPP2Save.Checked = _usuario.ProgramaPP2.Substring(1, 1) == "1" ? true : false;
                chkProgramaPP2Delete.Checked = _usuario.ProgramaPP2.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ConsultaPP2 != "")
            {
                chkConsultaPP2Open.Checked = _usuario.ConsultaPP2.Substring(0, 1) == "1" ? true : false;
                chkConsultaPP2Save.Checked = _usuario.ConsultaPP2.Substring(1, 1) == "1" ? true : false;
                chkConsultaPP2Delete.Checked = _usuario.ConsultaPP2.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ReportesPP2 != "")
            {
                chkReportesPP2Open.Checked = _usuario.ReportesPP2.Substring(0, 1) == "1" ? true : false;
                chkReportesPP2Save.Checked = _usuario.ReportesPP2.Substring(1, 1) == "1" ? true : false;
                chkReportesPP2Delete.Checked = _usuario.ReportesPP2.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.AusenciasPP2 != "")
            {
                chkAusenciasPP2Open.Checked = _usuario.AusenciasPP2.Substring(0, 1) == "1" ? true : false;
                chkAusenciasPP2Save.Checked = _usuario.AusenciasPP2.Substring(1, 1) == "1" ? true : false;
                chkAusenciasPP2Delete.Checked = _usuario.AusenciasPP2.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #endregion
            #region Mercadeo
            #region Cuotas
            if (_usuario.MttoCuotas != "")
            {
                chkMttoCuotasOpen.Checked = _usuario.MttoCuotas.Substring(0, 1) == "1" ? true : false;
                chkMttoCuotasSave.Checked = _usuario.MttoCuotas.Substring(1, 1) == "1" ? true : false;
                chkMttoCuotasDelete.Checked = _usuario.MttoCuotas.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ResultadosRutas != "")
            {
                chkResultadosRutasOpen.Checked = _usuario.ResultadosRutas.Substring(0, 1) == "1" ? true : false;
                chkResultadosRutasSave.Checked = _usuario.ResultadosRutas.Substring(1, 1) == "1" ? true : false;
                chkResultadosRutasDelete.Checked = _usuario.ResultadosRutas.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.VenUsuarioRuta != "")
            {
                chkUsuarioRutasOpen.Checked = _usuario.VenUsuarioRuta.Substring(0, 1) == "1" ? true : false;
                chkUsuarioRutasSave.Checked = _usuario.VenUsuarioRuta.Substring(1, 1) == "1" ? true : false;
                chkUsuarioRutasDelete.Checked = _usuario.VenUsuarioRuta.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region Logistica y despacho
            if (_usuario.EfectividadOperaciones != "")
            {
                chkEfectividadOperacionesOpen.Checked = _usuario.EfectividadOperaciones.Substring(0, 1) == "1" ? true : false;
                chkEfectividadOperacionesSave.Checked = _usuario.EfectividadOperaciones.Substring(1, 1) == "1" ? true : false;
                chkEfectividadOperacionesDelete.Checked = _usuario.EfectividadOperaciones.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region Cobranza
            if (_usuario.VenCobranza != "")
            {
                chkVenCobranzaOpen.Checked = _usuario.VenCobranza.Substring(0, 1) == "1" ? true : false;
                chkVenCobranzaSave.Checked = _usuario.VenCobranza.Substring(1, 1) == "1" ? true : false;
                chkVenCobranzaDelete.Checked = _usuario.VenCobranza.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.VenAvisoDeCobro != "")
            {
                chkVenAvisoDeCobroOpen.Checked = _usuario.VenAvisoDeCobro.Substring(0, 1) == "1" ? true : false;
                chkVenAvisoDeCobroSave.Checked = _usuario.VenAvisoDeCobro.Substring(1, 1) == "1" ? true : false;
                chkVenAvisoDeCobroDelete.Checked = _usuario.VenAvisoDeCobro.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region Evaluacion
            if (_usuario.VenAspecto != "")
            {
                chkVenAspectoOpen.Checked = _usuario.VenAspecto.Substring(0, 1) == "1" ? true : false;
                chkVenAspectoSave.Checked = _usuario.VenAspecto.Substring(1, 1) == "1" ? true : false;
                chkVenAspectoDelete.Checked = _usuario.VenAspecto.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.VenEvaluacionClienteTransportista!= "")
            {
                chkVenEvaluacionClienteTransportistaOpen.Checked = _usuario.VenEvaluacionClienteTransportista.Substring(0, 1) == "1" ? true : false;
                chkVenEvaluacionClienteTransportistaSave.Checked = _usuario.VenEvaluacionClienteTransportista.Substring(1, 1) == "1" ? true : false;
                chkVenEvaluacionClienteTransportistaDelete.Checked = _usuario.VenEvaluacionClienteTransportista.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.VenTrasnporte != "")
            {
                chkVenTransporteOpen.Checked = _usuario.VenTrasnporte.Substring(0, 1) == "1" ? true : false;
                chkVenTransporteSave.Checked = _usuario.VenTrasnporte.Substring(1, 1) == "1" ? true : false;
                chkVenTransporteDelete.Checked = _usuario.VenTrasnporte.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #endregion
            #region Compra
            #region Proveedor
            if (_usuario.ComProveedor != "")
            {
                chkComProveedorOpen.Checked = _usuario.ComProveedor.Substring(0, 1) == "1" ? true : false;
                chkComProveedorSave.Checked = _usuario.ComProveedor.Substring(1, 1) == "1" ? true : false;
                chkComProveedorDelete.Checked = _usuario.ComProveedor.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ComTipoProveedor != "")
            {
                chkComTipoProveedorOpen.Checked = _usuario.ComTipoProveedor.Substring(0, 1) == "1" ? true : false;
                chkComTipoProveedorSave.Checked = _usuario.ComTipoProveedor.Substring(1, 1) == "1" ? true : false;
                chkComTipoProveedorDelete.Checked = _usuario.ComTipoProveedor.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ComGrupoProveedor != "")
            {
                chkComGrupoProveedorOpen.Checked = _usuario.ComGrupoProveedor.Substring(0, 1) == "1" ? true : false;
                chkComGrupoProveedorSave.Checked = _usuario.ComGrupoProveedor.Substring(1, 1) == "1" ? true : false;
                chkComGrupoProveedorDelete.Checked = _usuario.ComGrupoProveedor.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ComRequisito != "")
            {
                chkComRequisitoOpen.Checked = _usuario.ComRequisito.Substring(0, 1) == "1" ? true : false;
                chkComRequisitoSave.Checked = _usuario.ComRequisito.Substring(1, 1) == "1" ? true : false;
                chkComRequisitoDelete.Checked = _usuario.ComRequisito.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ComEvaluaciones != "")
            {
                chkComEvaluacionesOpen.Checked = _usuario.ComEvaluaciones.Substring(0, 1) == "1" ? true : false;
                chkComEvaluacionesSave.Checked = _usuario.ComEvaluaciones.Substring(1, 1) == "1" ? true : false;
                chkComEvaluacionesDelete.Checked = _usuario.ComEvaluaciones.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region OrdenCompra
            if (_usuario.ComOrdenCompra != "")
            {
                chkComOrdenCompraOpen.Checked = _usuario.ComOrdenCompra.Substring(0, 1) == "1" ? true : false;
                chkComOrdenCompraSave.Checked = _usuario.ComOrdenCompra.Substring(1, 1) == "1" ? true : false;
                chkComOrdenCompraDelete.Checked = _usuario.ComOrdenCompra.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ComCondicionPago != "")
            {
                chkComCondicionPagoOpen.Checked = _usuario.ComCondicionPago.Substring(0, 1) == "1" ? true : false;
                chkComCondicionPagoSave.Checked = _usuario.ComCondicionPago.Substring(1, 1) == "1" ? true : false;
                chkComCondicionPagoDelete.Checked = _usuario.ComCondicionPago.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ComRecepcion != "")
            {
                chkComRecepcionOpen.Checked = _usuario.ComRecepcion.Substring(0, 1) == "1" ? true : false;
                chkComRecepcionSave.Checked = _usuario.ComRecepcion.Substring(1, 1) == "1" ? true : false;
                chkComRecepcionDelete.Checked = _usuario.ComRecepcion.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ComAprobarOrdenCompra != "")
            {
                chkComAprobarOrdenCompraOpen.Checked = _usuario.ComAprobarOrdenCompra.Substring(0, 1) == "1" ? true : false;
                chkComAprobarOrdenCompraSave.Checked = _usuario.ComAprobarOrdenCompra.Substring(1, 1) == "1" ? true : false;
                chkComAprobarOrdenCompraDelete.Checked = _usuario.ComAprobarOrdenCompra.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ComEliminarOrdenCompra != "")
            {
                chkComEliminarOrdenCompraOpen.Checked = _usuario.ComEliminarOrdenCompra.Substring(0, 1) == "1" ? true : false;
                chkComEliminarOrdenCompraSave.Checked = _usuario.ComEliminarOrdenCompra.Substring(1, 1) == "1" ? true : false;
                chkComEliminarOrdenCompraDelete.Checked = _usuario.ComEliminarOrdenCompra.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ComRequisicionDeCompra != "")
            {
                chkComRequisicionDeCompraOpen.Checked = _usuario.ComRequisicionDeCompra.Substring(0, 1) == "1" ? true : false;
                chkComRequisicionDeCompraSave.Checked = _usuario.ComRequisicionDeCompra.Substring(1, 1) == "1" ? true : false;
                chkComRequisicionDeCompraDelete.Checked = _usuario.ComRequisicionDeCompra.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region Evaluaciones
            if (_usuario.ComAspecto != "")
            {
                chkComAspectoOpen.Checked = _usuario.ComAspecto.Substring(0, 1) == "1" ? true : false;
                chkComAspectoSave.Checked = _usuario.ComAspecto.Substring(1, 1) == "1" ? true : false;
                chkComAspectoDelete.Checked = _usuario.ComAspecto.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ComHistoricoDeEvaluacion != "")
            {
                chkComHistoricoDeEvaluacionOpen.Checked = _usuario.ComHistoricoDeEvaluacion.Substring(0, 1) == "1" ? true : false;
                chkComHistoricoDeEvaluacionSave.Checked = _usuario.ComHistoricoDeEvaluacion.Substring(1, 1) == "1" ? true : false;
                chkComHistoricoDeEvaluacionDelete.Checked = _usuario.ComHistoricoDeEvaluacion.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.ComReporte != "")
            {
                chkComReporteOpen.Checked = _usuario.ComReporte.Substring(0, 1) == "1" ? true : false;
                chkComReporteSave.Checked = _usuario.ComReporte.Substring(1, 1) == "1" ? true : false;
                chkComReporteDelete.Checked = _usuario.ComReporte.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #endregion
            #region Inventario
            #region Articulo
            if (_usuario.InvArticulo != "")
            {
                chkInvArticuloOpen.Checked = _usuario.InvArticulo.Substring(0, 1) == "1" ? true : false;
                chkInvArticuloSave.Checked = _usuario.InvArticulo.Substring(1, 1) == "1" ? true : false;
                chkInvArticuloDelete.Checked = _usuario.InvArticulo.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvUnidadMedida != "")
            {
                chkInvUnidadMedidaOpen.Checked = _usuario.InvUnidadMedida.Substring(0, 1) == "1" ? true : false;
                chkInvUnidadMedidaSave.Checked = _usuario.InvUnidadMedida.Substring(1, 1) == "1" ? true : false;
                chkInvUnidadMedidaDelete.Checked = _usuario.InvUnidadMedida.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region Almacen
            if (_usuario.InvAlmacen != "")
            {
                chkInvAlmacenOpen.Checked = _usuario.InvAlmacen.Substring(0, 1) == "1" ? true : false;
                chkInvAlmacenSave.Checked = _usuario.InvAlmacen.Substring(1, 1) == "1" ? true : false;
                chkInvAlmacenDelete.Checked = _usuario.InvAlmacen.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvMovimiento != "")
            {
                chkInvMovimientoOpen.Checked = _usuario.InvMovimiento.Substring(0, 1) == "1" ? true : false;
                chkInvMovimientoSave.Checked = _usuario.InvMovimiento.Substring(1, 1) == "1" ? true : false;
                chkInvMovimientoDelete.Checked = _usuario.InvMovimiento.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvTipoAlmacen != "")
            {
                chkInvTipoAlmacenOpen.Checked = _usuario.InvTipoAlmacen.Substring(0, 1) == "1" ? true : false;
                chkInvTipoAlmacenSave.Checked = _usuario.InvTipoAlmacen.Substring(1, 1) == "1" ? true : false;
                chkInvTipoAlmacenDelete.Checked = _usuario.InvTipoAlmacen.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvTipoMovimiento != "")
            {
                chkInvTipoMovimientoOpen.Checked = _usuario.InvTipoMovimiento.Substring(0, 1) == "1" ? true : false;
                chkInvTipoMovimientoSave.Checked = _usuario.InvTipoMovimiento.Substring(1, 1) == "1" ? true : false;
                chkInvTipoMovimientoDelete.Checked = _usuario.InvTipoMovimiento.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region Transferencia
            if (_usuario.InvTransferencia != "")
            {
                chkInvTransferenciaOpen.Checked = _usuario.InvTransferencia.Substring(0, 1) == "1" ? true : false;
                chkInvTransferenciaSave.Checked = _usuario.InvTransferencia.Substring(1, 1) == "1" ? true : false;
                chkInvTransferenciaDelete.Checked = _usuario.InvTransferencia.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvAprobarTransferencia != "")
            {
                chkInvAprobarTransferenciaOpen.Checked = _usuario.InvAprobarTransferencia.Substring(0, 1) == "1" ? true : false;
                chkInvAprobarTransferenciaSave.Checked = _usuario.InvAprobarTransferencia.Substring(1, 1) == "1" ? true : false;
                chkInvAprobarTransferenciaDelete.Checked = _usuario.InvAprobarTransferencia.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region Ajuste
            if (_usuario.InvAjuste != "")
            {
                chkInvAjusteOpen.Checked = _usuario.InvAjuste.Substring(0, 1) == "1" ? true : false;
                chkInvAjusteSave.Checked = _usuario.InvAjuste.Substring(1, 1) == "1" ? true : false;
                chkInvAjusteDelete.Checked = _usuario.InvAjuste.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvAprobarAjuste != "")
            {
                chkInvAprobarAjusteOpen.Checked = _usuario.InvAprobarAjuste.Substring(0, 1) == "1" ? true : false;
                chkInvAprobarAjusteSave.Checked = _usuario.InvAprobarAjuste.Substring(1, 1) == "1" ? true : false;
                chkInvAprobarAjusteDelete.Checked = _usuario.InvAprobarAjuste.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region ProductoCartonBolsa
            if (_usuario.InvProductoCartonBolsa != "")
            {
                chkInvProductoCartonBolsaOpen.Checked = _usuario.InvProductoCartonBolsa.Substring(0, 1) == "1" ? true : false;
                chkInvProductoCartonBolsaSave.Checked = _usuario.InvProductoCartonBolsa.Substring(1, 1) == "1" ? true : false;
                chkInvProductoCartonBolsaDelete.Checked = _usuario.InvProductoCartonBolsa.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvRequisicion != "")
            {
                chkInvRequisicionOpen.Checked = _usuario.InvRequisicion.Substring(0, 1) == "1" ? true : false;
                chkInvRequisicionSave.Checked = _usuario.InvRequisicion.Substring(1, 1) == "1" ? true : false;
                chkInvRequisicionDelete.Checked = _usuario.InvRequisicion.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvExistencia != "")
            {
                chkInvExistenciaOpen.Checked = _usuario.InvExistencia.Substring(0, 1) == "1" ? true : false;
                chkInvExistenciaSave.Checked = _usuario.InvExistencia.Substring(1, 1) == "1" ? true : false;
                chkInvExistenciaDelete.Checked = _usuario.InvExistencia.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region MateriaPrima
            if (_usuario.InvArticuloTipoMateriaPrima != "")
            {
                chkInvArticuloTipoMateriaPrimaOpen.Checked = _usuario.InvArticuloTipoMateriaPrima.Substring(0, 1) == "1" ? true : false;
                chkInvArticuloTipoMateriaPrimaSave.Checked = _usuario.InvArticuloTipoMateriaPrima.Substring(1, 1) == "1" ? true : false;
                chkInvArticuloTipoMateriaPrimaDelete.Checked = _usuario.InvArticuloTipoMateriaPrima.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvMateriaPrimaRequisicion != "")
            {
                chkInvMateriaPrimaRequisicionOpen.Checked = _usuario.InvMateriaPrimaRequisicion.Substring(0, 1) == "1" ? true : false;
                chkInvMateriaPrimaRequisicionSave.Checked = _usuario.InvMateriaPrimaRequisicion.Substring(1, 1) == "1" ? true : false;
                chkInvMateriaPrimaRequisicionDelete.Checked = _usuario.InvMateriaPrimaRequisicion.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvMateriaPrimaTraslados != "")
            {
                chkInvMateriaPrimaTrasladosOpen.Checked = _usuario.InvMateriaPrimaTraslados.Substring(0, 1) == "1" ? true : false;
                chkInvMateriaPrimaTrasladosSave.Checked = _usuario.InvMateriaPrimaTraslados.Substring(1, 1) == "1" ? true : false;
                chkInvMateriaPrimaTrasladosDelete.Checked = _usuario.InvMateriaPrimaTraslados.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvMateriaPrimaRecepcion != "")
            {
                chkInvMateriaPrimaRecepcionOpen.Checked = _usuario.InvMateriaPrimaRecepcion.Substring(0, 1) == "1" ? true : false;
                chkInvMateriaPrimaRecepcionSave.Checked = _usuario.InvMateriaPrimaRecepcion.Substring(1, 1) == "1" ? true : false;
                chkInvMateriaPrimaRecepcionDelete.Checked = _usuario.InvMateriaPrimaRecepcion.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region ProductoTerminado
            if (_usuario.InvProductoTerminadoEstructura != "")
            {
                chkInvProductoTerminadoEstructuraOpen.Checked = _usuario.InvProductoTerminadoEstructura.Substring(0, 1) == "1" ? true : false;
                chkInvProductoTerminadoEstructuraSave.Checked = _usuario.InvProductoTerminadoEstructura.Substring(1, 1) == "1" ? true : false;
                chkInvProductoTerminadoEstructuraDelete.Checked = _usuario.InvProductoTerminadoEstructura.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvProductoTerminadoMovimiento != "")
            {
                chkInvProductoTerminadoMovimientoOpen.Checked = _usuario.InvProductoTerminadoMovimiento.Substring(0, 1) == "1" ? true : false;
                chkInvProductoTerminadoMovimientoSave.Checked = _usuario.InvProductoTerminadoMovimiento.Substring(1, 1) == "1" ? true : false;
                chkInvProductoTerminadoMovimientoDelete.Checked = _usuario.InvProductoTerminadoMovimiento.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.InvProductoTerminadoExistencia != "")
            {
                chkInvProductoTerminadoExistenciaOpen.Checked = _usuario.InvProductoTerminadoExistencia.Substring(0, 1) == "1" ? true : false;
                chkInvProductoTerminadoExistenciaSave.Checked = _usuario.InvProductoTerminadoExistencia.Substring(1, 1) == "1" ? true : false;
                chkInvProductoTerminadoExistenciaDelete.Checked = _usuario.InvProductoTerminadoExistencia.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #endregion
            #region SHAyCalidad
            #region SGC
            if (_usuario.SGC != "")
            {
                chkSGCOpen.Checked = _usuario.SGC.Substring(0, 1) == "1" ? true : false;
                chkSGCSave.Checked = _usuario.SGC.Substring(1, 1) == "1" ? true : false;
                chkSGCDelete.Checked = _usuario.SGC.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcEstadoAccion != "")
            {
                chkSGCEstadoAccionOpen.Checked = _usuario.SgcEstadoAccion.Substring(0, 1) == "1" ? true : false;
                chkSGCEstadoAccionSave.Checked = _usuario.SgcEstadoAccion.Substring(1, 1) == "1" ? true : false;
                chkSGCEstadoAccionDelete.Checked = _usuario.SgcEstadoAccion.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcTipoAccion != "")
            {
                chkSGCTipoAccionOpen.Checked = _usuario.SgcTipoAccion.Substring(0, 1) == "1" ? true : false;
                chkSGCTipoAccionSave.Checked = _usuario.SgcTipoAccion.Substring(1, 1) == "1" ? true : false;
                chkSGCTipoAccionDelete.Checked = _usuario.SgcTipoAccion.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcProceso != "")
            {
                chkSGCProcesoOpen.Checked = _usuario.SgcProceso.Substring(0, 1) == "1" ? true : false;
                chkSGCProcesoSave.Checked = _usuario.SgcProceso.Substring(1, 1) == "1" ? true : false;
                chkSGCProcesoDelete.Checked = _usuario.SgcProceso.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcViaDeteccion != "")
            {
                chkSGCViaDeteccionOpen.Checked = _usuario.SgcViaDeteccion.Substring(0, 1) == "1" ? true : false;
                chkSGCViaDeteccionSave.Checked = _usuario.SgcViaDeteccion.Substring(1, 1) == "1" ? true : false;
                chkSGCViaDeteccionDelete.Checked = _usuario.SgcViaDeteccion.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcAreaImpacto != "")
            {
                chkSGCAreaImpactoOpen.Checked = _usuario.SgcAreaImpacto.Substring(0, 1) == "1" ? true : false;
                chkSGCAreaImpactoSave.Checked = _usuario.SgcAreaImpacto.Substring(1, 1) == "1" ? true : false;
                chkSGCAreaImpactoDelete.Checked = _usuario.SgcAreaImpacto.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcTipoProductoNoConforme != "")
            {
                chkSGCTipoPNCOpen.Checked = _usuario.SgcTipoProductoNoConforme.Substring(0, 1) == "1" ? true : false;
                chkSGCTipoPNCSave.Checked = _usuario.SgcTipoProductoNoConforme.Substring(1, 1) == "1" ? true : false;
                chkSGCTipoPNCDelete.Checked = _usuario.SgcTipoProductoNoConforme.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcUsuarioProceso != "")
            {
                chkSGCUsuarioProcesoOpen.Checked = _usuario.SgcUsuarioProceso.Substring(0, 1) == "1" ? true : false;
                chkSGCUsuarioProcesoSave.Checked = _usuario.SgcUsuarioProceso.Substring(1, 1) == "1" ? true : false;
                chkSGCUsuarioProcesoDelete.Checked = _usuario.SgcUsuarioProceso.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcIndicador != "")
            {
                chkSGCIndicadorOpen.Checked = _usuario.SgcIndicador.Substring(0, 1) == "1" ? true : false;
                chkSGCIndicadorSave.Checked = _usuario.SgcIndicador.Substring(1, 1) == "1" ? true : false;
                chkSGCIndicadorDelete.Checked = _usuario.SgcIndicador.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region Acción
            if (_usuario.SgcAccion != "")
            {
                chkSGCAccionOpen.Checked = _usuario.SgcAccion.Substring(0, 1) == "1" ? true : false;
                chkSGCAccionSave.Checked = _usuario.SgcAccion.Substring(1, 1) == "1" ? true : false;
                chkSGCAccionDelete.Checked = _usuario.SgcAccion.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcSeguimientoAccion != "")
            {
                chkSGCSeguimientoAccionOpen.Checked = _usuario.SgcSeguimientoAccion.Substring(0, 1) == "1" ? true : false;
                chkSGCSeguimientoAccionSave.Checked = _usuario.SgcSeguimientoAccion.Substring(1, 1) == "1" ? true : false;
                chkSGCSeguimientoAccionDelete.Checked = _usuario.SgcSeguimientoAccion.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcCerrarAccion != "")
            {
                chkSGCCerrarAccionOpen.Checked = _usuario.SgcCerrarAccion.Substring(0, 1) == "1" ? true : false;
                chkSGCCerrarAccionSave.Checked = _usuario.SgcCerrarAccion.Substring(1, 1) == "1" ? true : false;
                chkSGCCerrarAccionDelete.Checked = _usuario.SgcCerrarAccion.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcAvanceAccion != "")
            {
                chkSGCAvanceAccionOpen.Checked = _usuario.SgcAvanceAccion.Substring(0, 1) == "1" ? true : false;
                chkSGCAvanceAccionSave.Checked = _usuario.SgcAvanceAccion.Substring(1, 1) == "1" ? true : false;
                chkSGCAvanceAccionDelete.Checked = _usuario.SgcAvanceAccion.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcAccionesParaComite != "")
            {
                chkSGCAccionesParaComiteOpen.Checked = _usuario.SgcAccionesParaComite.Substring(0, 1) == "1" ? true : false;
                chkSGCAccionesParaComiteSave.Checked = _usuario.SgcAccionesParaComite.Substring(1, 1) == "1" ? true : false;
                chkSGCAccionesParaComiteDelete.Checked = _usuario.SgcAccionesParaComite.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region Atributos de Calidad
            if (_usuario.SgcAtributosDeCalidad != "")
            {
                chkSGCAtributosDeCalidadOpen.Checked = _usuario.SgcAtributosDeCalidad.Substring(0, 1) == "1" ? true : false;
                chkSGCAtributosDeCalidadSave.Checked = _usuario.SgcAtributosDeCalidad.Substring(1, 1) == "1" ? true : false;
                chkSGCAtributosDeCalidadDelete.Checked = _usuario.SgcAtributosDeCalidad.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.SgcAnalisisDeAtributos != "")
            {
                chkSGCAnalisisDeAtributosOpen.Checked = _usuario.SgcAnalisisDeAtributos.Substring(0, 1) == "1" ? true : false;
                chkSGCAnalisisDeAtributosSave.Checked = _usuario.SgcAnalisisDeAtributos.Substring(1, 1) == "1" ? true : false;
                chkSGCAnalisisDeAtributosDelete.Checked = _usuario.SgcAnalisisDeAtributos.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #endregion
            #region Mantenimiento
            #region AusenciasMtto
            if (_usuario.ManAusencias != "")
            {
                chkAusenciasMttoOpen.Checked = _usuario.ManAusencias.Substring(0, 1) == "1" ? true : false;
                chkAusenciasMttoSave.Checked = _usuario.ManAusencias.Substring(1, 1) == "1" ? true : false;
                chkAusenciasMttoDelete.Checked = _usuario.ManAusencias.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #endregion
            #region RRHH
            #region AusenciasRRHH
            if (_usuario.RRHHAusencia != "")
            {
                chkAusenciasRRHHOpen.Checked = _usuario.RRHHAusencia.Substring(0, 1) == "1" ? true : false;
                chkAusenciasRRHHSave.Checked = _usuario.RRHHAusencia.Substring(1, 1) == "1" ? true : false;
                chkAusenciasRRHHDelete.Checked = _usuario.RRHHAusencia.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.RRHHReporte != "")
            {
                chkRRHHReporteOpen.Checked = _usuario.RRHHReporte.Substring(0, 1) == "1" ? true : false;
                chkRRHHReporteSave.Checked = _usuario.RRHHReporte.Substring(1, 1) == "1" ? true : false;
                chkRRHHReporteDelete.Checked = _usuario.RRHHReporte.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.RRHHHorasNocturnas != "")
            {
                chkRRHHHorasNocturnasOpen.Checked = _usuario.RRHHHorasNocturnas.Substring(0, 1) == "1" ? true : false;
                chkRRHHHorasNocturnasSave.Checked = _usuario.RRHHHorasNocturnas.Substring(1, 1) == "1" ? true : false;
                chkRRHHHorasNocturnasDelete.Checked = _usuario.RRHHHorasNocturnas.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region TrabajadorRRHH
            if (_usuario.RRHHTrabajador != "")
            {
                chkTrabajadorRRHHOpen.Checked = _usuario.RRHHTrabajador.Substring(0, 1) == "1" ? true : false;
                chkTrabajadorRRHHSave.Checked = _usuario.RRHHTrabajador.Substring(1, 1) == "1" ? true : false;
                chkTrabajadorRRHHDelete.Checked = _usuario.RRHHTrabajador.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.RRHHTrabajador != "")
            {
                chkRRHHAsignarHorarioOpen.Checked = _usuario.RRHHAsignarHorario.Substring(0, 1) == "1" ? true : false;
                chkRRHHAsignarHorarioSave.Checked = _usuario.RRHHAsignarHorario.Substring(1, 1) == "1" ? true : false;
                chkRRHHAsignarHorarioDelete.Checked = _usuario.RRHHAsignarHorario.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region EvaluacionRRHH
            if (_usuario.RRHHEvaluacion != "")
            {
                chkRRHHEvaluacionOpen.Checked = _usuario.RRHHEvaluacion.Substring(0, 1) == "1" ? true : false;
                chkRRHHEvaluacionSave.Checked = _usuario.RRHHEvaluacion.Substring(1, 1) == "1" ? true : false;
                chkRRHHEvaluacionDelete.Checked = _usuario.RRHHEvaluacion.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region Formacion
            if (_usuario.RRHHFormacion != "")
            {
                chkRRHHFormacionOpen.Checked = _usuario.RRHHFormacion.Substring(0, 1) == "1" ? true : false;
                chkRRHHFormacionSave.Checked = _usuario.RRHHFormacion.Substring(1, 1) == "1" ? true : false;
                chkRRHHFormacionDelete.Checked = _usuario.RRHHFormacion.Substring(2, 1) == "1" ? true : false;
            }
            if (_usuario.RRHHFormacionConfiguracion != "")
            {
                chkRRHHFormacionConfiguracionOpen.Checked = _usuario.RRHHFormacionConfiguracion.Substring(0, 1) == "1" ? true : false;
                chkRRHHFormacionConfiguracionSave.Checked = _usuario.RRHHFormacionConfiguracion.Substring(1, 1) == "1" ? true : false;
                chkRRHHFormacionConfiguracionDelete.Checked = _usuario.RRHHFormacionConfiguracion.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region NivelRRHH
            if (_usuario.RRHHNivel != "")
            {
                chkRRHHNivelOpen.Checked = _usuario.RRHHNivel.Substring(0, 1) == "1" ? true : false;
                chkRRHHNivelSave.Checked = _usuario.RRHHNivel.Substring(1, 1) == "1" ? true : false;
                chkRRHHNivelDelete.Checked = _usuario.RRHHNivel.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region FactorRRHH
            if (_usuario.RRHHFactor != "")
            {
                chkRRHHFactorOpen.Checked = _usuario.RRHHFactor.Substring(0, 1) == "1" ? true : false;
                chkRRHHFactorSave.Checked = _usuario.RRHHFactor.Substring(1, 1) == "1" ? true : false;
                chkRRHHFactorDelete.Checked = _usuario.RRHHFactor.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region PeriodoRRHH
            if (_usuario.RRHHPeriodo != "")
            {
                chkRRHHPeriodoOpen.Checked = _usuario.RRHHPeriodo.Substring(0, 1) == "1" ? true : false;
                chkRRHHPeriodoSave.Checked = _usuario.RRHHPeriodo.Substring(1, 1) == "1" ? true : false;
                chkRRHHPeriodoDelete.Checked = _usuario.RRHHPeriodo.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region RangoRRHH
            if (_usuario.RRHHRango != "")
            {
                chkRRHHRangoOpen.Checked = _usuario.RRHHRango.Substring(0, 1) == "1" ? true : false;
                chkRRHHRangoSave.Checked = _usuario.RRHHRango.Substring(1, 1) == "1" ? true : false;
                chkRRHHRangoDelete.Checked = _usuario.RRHHRango.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region CargoRRHH
            if (_usuario.RRHHCargo != "")
            {
                chkRRHHCargoOpen.Checked = _usuario.RRHHCargo.Substring(0, 1) == "1" ? true : false;
                chkRRHHCargoSave.Checked = _usuario.RRHHCargo.Substring(1, 1) == "1" ? true : false;
                chkRRHHCargoDelete.Checked = _usuario.RRHHCargo.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #region MatrizIdealRRHH
            if (_usuario.RRHHMatrizIdeal != "")
            {
                chkRRHHMatrizIdealOpen.Checked = _usuario.RRHHMatrizIdeal.Substring(0, 1) == "1" ? true : false;
                chkRRHHMatrizIdealSave.Checked = _usuario.RRHHMatrizIdeal.Substring(1, 1) == "1" ? true : false;
                chkRRHHMatrizIdealDelete.Checked = _usuario.RRHHMatrizIdeal.Substring(2, 1) == "1" ? true : false;
            }
            #endregion
            #endregion
        }
        else
        {
            LimpiarControles();
            lblInfo.Text = "No existe el usuario, se creara uno nuevo al presionar el botón Guardar";
            lblInfo.ForeColor = Color.Orange;
        }
        
    }

    private void LimpiarControles()
    {
        txtUserName.ToolTip = "";
        txtNombre.Text = "";
        chkActivo.Checked = false;
        txtCorreoElectrónico.Text = "";

        #region Administración
        //// Banco
        chkAdmBancoOpen.Checked = false; chkAdmBancoSave.Checked = false; chkAdmBancoDelete.Checked = false;
        chkAdmDisponibilidadOpen.Checked = false; chkAdmDisponibilidadSave.Checked = false; chkAdmDisponibilidadDelete.Checked = false;
        #endregion
        #region Operaciones
        chkTableroIndicadoresPlantas.Checked = false;
        chkOpeExistenciaInventario.Checked = false;
        chkOpeAprobarProgramaDeProduccion.Checked = false;
        //// Producto
        chkProductoOpen.Checked = false; chkProductoSave.Checked = false; chkProductoDelete.Checked = false;
        chkCategoriaOpen.Checked = false; chkCategoriaSave.Checked = false; chkCategoriaDelete.Checked = false;
        chkTipoEmpaqueOpen.Checked = false; chkTipoEmpaqueSave.Checked = false; chkTipoEmpaqueDelete.Checked = false;

        //// Planta
        chkPlantaOpen.Checked = false; chkPlantaSave.Checked = false; chkPlantaDelete.Checked = false;
        chkMaquinaOpen.Checked = false; chkMaquinaSave.Checked = false; chkMaquinaDelete.Checked = false;
        chkTurnoOpen.Checked = false; chkTurnoSave.Checked = false; chkTurnoDelete.Checked = false;
        chkRolesOpen.Checked = false; chkRolesSave.Checked = false; chkRolesDelete.Checked = false;
        chkMoldeOpen.Checked = false; chkMoldeSave.Checked = false; chkMoldeDelete.Checked = false;
        chkLaminadoraOpen.Checked = false; chkLaminadoraSave.Checked = false; ; chkLaminadoraDelete.Checked = false;
        chkCausasOpen.Checked = false; chkCausasSave.Checked = false; chkCausasDelete.Checked = false;
        chkGrupoCausasOpen.Checked = false; chkGrupoCausasSave.Checked = false; chkGrupoCausasDelete.Checked = false;
        chkTipoAusenciaOpen.Checked = false; chkTipoAusenciaSave.Checked = false; chkTipoAusenciaDelete.Checked = false;
        chkMateriaPrimaOpen.Checked = false; chkMateriaPrimaSave.Checked = false; chkMateriaPrimaDelete.Checked = false;

        //// PS
        chkProduccionPSOpen.Checked = false; chkProduccionPSSave.Checked = false; chkProduccionPSDelete.Checked = false;
        chkProgramaPSOpen.Checked = false; chkProgramaPSSave.Checked = false; chkProgramaPSDelete.Checked = false;
        chkConsultaPSOpen.Checked = false; chkConsultaPSSave.Checked = false; chkConsultaPSDelete.Checked = false;
        chkReportesPSOpen.Checked = false; chkReportesPSSave.Checked = false; chkReportesPSDelete.Checked = false;
        chkLaminacionPSOpen.Checked = false; chkLaminacionPSSave.Checked = false; chkLaminacionPSDelete.Checked = false;
        chkAusenciasPSOpen.Checked = false; chkAusenciasPSSave.Checked = false; chkAusenciasPSDelete.Checked = false;

        //// PP
        chkProduccionPPOpen.Checked = false; chkProduccionPPSave.Checked = false; chkProduccionPPDelete.Checked = false;
        chkProgramaPPOpen.Checked = false; chkProgramaPPSave.Checked = false; chkProgramaPPDelete.Checked = false;
        chkConsultaPPOpen.Checked = false; chkConsultaPPSave.Checked = false; chkConsultaPPDelete.Checked = false;
        chkReportesPPOpen.Checked = false; chkReportesPPSave.Checked = false; chkReportesPPDelete.Checked = false;
        chkLaminacionPPOpen.Checked = false; chkLaminacionPPSave.Checked = false; chkLaminacionPPDelete.Checked = false;
        chkAusenciasPPOpen.Checked = false; chkAusenciasPPSave.Checked = false; chkAusenciasPPDelete.Checked = false;

        //// PP2
        chkProduccionPP2Open.Checked = false; chkProduccionPP2Save.Checked = false; chkProduccionPP2Delete.Checked = false;
        chkProgramaPP2Open.Checked = false; chkProgramaPP2Save.Checked = false; chkProgramaPP2Delete.Checked = false;
        chkConsultaPP2Open.Checked = false; chkConsultaPP2Save.Checked = false; chkConsultaPP2Delete.Checked = false;
        chkReportesPP2Open.Checked = false; chkReportesPP2Save.Checked = false; chkReportesPP2Delete.Checked = false;
        chkAusenciasPP2Open.Checked = false; chkAusenciasPP2Save.Checked = false; chkAusenciasPP2Delete.Checked = false;
        #endregion
        #region Mercadeo
        //// Cuotas
        chkMttoCuotasOpen.Checked = false; chkMttoCuotasSave.Checked = false; chkMttoCuotasDelete.Checked = false;
        chkResultadosRutasOpen.Checked = false; chkResultadosRutasSave.Checked = false; chkResultadosRutasDelete.Checked = false;
        chkUsuarioRutasOpen.Checked = false; chkUsuarioRutasSave.Checked = false; chkUsuarioRutasDelete.Checked = false;

        //// Logística y despacho
        chkEfectividadOperacionesOpen.Checked = false; chkEfectividadOperacionesSave.Checked = false; chkEfectividadOperacionesDelete.Checked = false;

        //// Cobranza
        chkVenCobranzaOpen.Checked = false; chkVenCobranzaSave.Checked = false; chkVenCobranzaDelete.Checked = false;
        chkVenAvisoDeCobroOpen.Checked = false; chkVenAvisoDeCobroSave.Checked = false; chkVenAvisoDeCobroDelete.Checked = false;

        //// VenEvaluacion
        chkVenAspectoOpen.Checked = false; chkVenAspectoSave.Checked = false; chkVenAspectoDelete.Checked = false;
        chkVenEvaluacionClienteTransportistaOpen.Checked = false; chkVenEvaluacionClienteTransportistaSave.Checked = false; chkVenEvaluacionClienteTransportistaDelete.Checked = false;
        chkVenTransporteOpen.Checked = false; chkVenTransporteSave.Checked = false; chkVenTransporteDelete.Checked = false;
        #endregion
        #region Compra
        //// Proveedor
        chkComProveedorOpen.Checked = false; chkComProveedorSave.Checked = false; chkComProveedorDelete.Checked = false;
        chkComTipoProveedorOpen.Checked = false; chkComTipoProveedorSave.Checked = false; chkComTipoProveedorDelete.Checked = false;
        chkComGrupoProveedorOpen.Checked = false; chkComGrupoProveedorSave.Checked = false; chkComGrupoProveedorDelete.Checked = false;
        chkComRequisitoOpen.Checked = false; chkComRequisitoSave.Checked = false; chkComRequisitoDelete.Checked = false;
        chkComEvaluacionesOpen.Checked = false; chkComEvaluacionesSave.Checked = false; chkComEvaluacionesDelete.Checked = false;

        //// OrdenCompra
        chkComOrdenCompraOpen.Checked = false; chkComOrdenCompraSave.Checked = false; chkComOrdenCompraDelete.Checked = false;
        chkComCondicionPagoOpen.Checked = false; chkComCondicionPagoSave.Checked = false; chkComCondicionPagoDelete.Checked = false;
        chkComRecepcionOpen.Checked = false; chkComRecepcionSave.Checked = false; chkComRecepcionDelete.Checked = false;
        chkComAprobarOrdenCompraOpen.Checked = false; chkComAprobarOrdenCompraSave.Checked = false; chkComAprobarOrdenCompraDelete.Checked = false;
        chkComEliminarOrdenCompraOpen.Checked = false; chkComEliminarOrdenCompraSave.Checked = false; chkComEliminarOrdenCompraDelete.Checked = false;
        chkComRequisicionDeCompraOpen.Checked = false; chkComRequisicionDeCompraSave.Checked = false; chkComRequisicionDeCompraDelete.Checked = false;

        //// Evaluaciones
        chkComAspectoOpen.Checked = false; chkComAspectoSave.Checked = false; chkComAspectoDelete.Checked = false;
        chkComHistoricoDeEvaluacionOpen.Checked = false; chkComHistoricoDeEvaluacionSave.Checked = false; chkComHistoricoDeEvaluacionDelete.Checked = false;
        chkComReporteOpen.Checked = false; chkComReporteSave.Checked = false; chkComReporteDelete.Checked = false;
        #endregion
        #region Inventario
        //// Articulo
        chkInvArticuloOpen.Checked = false; chkInvArticuloSave.Checked = false; chkInvArticuloDelete.Checked = false;
        chkInvUnidadMedidaOpen.Checked = false; chkInvUnidadMedidaSave.Checked = false; chkInvUnidadMedidaDelete.Checked = false;
        //// Almacen
        chkInvAlmacenOpen.Checked = false; chkInvAlmacenSave.Checked = false; chkInvAlmacenDelete.Checked = false;
        chkInvTipoAlmacenOpen.Checked = false; chkInvTipoAlmacenSave.Checked = false; chkInvTipoAlmacenDelete.Checked = false;
        chkInvMovimientoOpen.Checked = false; chkInvMovimientoSave.Checked = false; chkInvMovimientoDelete.Checked = false;
        chkInvTipoMovimientoOpen.Checked = false; chkInvTipoMovimientoSave.Checked = false; chkInvTipoMovimientoDelete.Checked = false;
        //// Transferencias
        chkInvTransferenciaOpen.Checked = false; chkInvTransferenciaSave.Checked = false; chkInvTransferenciaDelete.Checked = false;
        chkInvAprobarTransferenciaOpen.Checked = false; chkInvAprobarTransferenciaSave.Checked = false; chkInvAprobarTransferenciaDelete.Checked = false;
        //// Ajustes
        chkInvAjusteOpen.Checked = false; chkInvAjusteSave.Checked = false; chkInvAjusteDelete.Checked = false;
        chkInvAprobarAjusteOpen.Checked = false; chkInvAprobarAjusteSave.Checked = false; chkInvAprobarAjusteDelete.Checked = false;
        //// Cartones y bolsas
        chkInvProductoCartonBolsaOpen.Checked = false; chkInvProductoCartonBolsaSave.Checked = false; chkInvProductoCartonBolsaDelete.Checked = false;
        chkInvRequisicionOpen.Checked = false; chkInvRequisicionSave.Checked = false; chkInvRequisicionDelete.Checked = false;
        chkInvExistenciaOpen.Checked = false; chkInvExistenciaSave.Checked = false; chkInvExistenciaDelete.Checked = false;
        //// Materia prima
        chkInvArticuloTipoMateriaPrimaOpen.Checked = false; chkInvArticuloTipoMateriaPrimaSave.Checked = false; chkInvArticuloTipoMateriaPrimaDelete.Checked = false;
        chkInvMateriaPrimaRequisicionOpen.Checked = false; chkInvMateriaPrimaRequisicionSave.Checked = false; chkInvMateriaPrimaRequisicionDelete.Checked = false;
        chkInvMateriaPrimaTrasladosOpen.Checked = false; chkInvMateriaPrimaTrasladosSave.Checked = false; chkInvMateriaPrimaTrasladosDelete.Checked = false;
        chkInvMateriaPrimaRecepcionOpen.Checked = false; chkInvMateriaPrimaRecepcionSave.Checked = false; chkInvMateriaPrimaRecepcionDelete.Checked = false;
        //// Producto terminado
        chkInvProductoTerminadoEstructuraOpen.Checked = false; chkInvProductoTerminadoEstructuraSave.Checked = false; chkInvProductoTerminadoEstructuraDelete.Checked = false;
        chkInvProductoTerminadoMovimientoOpen.Checked = false; chkInvProductoTerminadoMovimientoSave.Checked = false; chkInvProductoTerminadoMovimientoDelete.Checked = false;
        chkInvProductoTerminadoExistenciaOpen.Checked = false; chkInvProductoTerminadoExistenciaSave.Checked = false; chkInvProductoTerminadoExistenciaDelete.Checked = false;
        #endregion
        #region SHAyCalidad
        //// SGC
        chkSGCOpen.Checked = false; chkSGCSave.Checked = false; chkSGCDelete.Checked = false;
        chkSGCEstadoAccionOpen.Checked = false; chkSGCEstadoAccionSave.Checked = false; chkSGCEstadoAccionDelete.Checked = false;
        chkSGCTipoAccionOpen.Checked = false; chkSGCTipoAccionSave.Checked = false; chkSGCTipoAccionDelete.Checked = false;
        chkSGCProcesoOpen.Checked = false; chkSGCProcesoSave.Checked = false; chkSGCProcesoDelete.Checked = false;
        chkSGCViaDeteccionOpen.Checked = false; chkSGCViaDeteccionSave.Checked = false; chkSGCViaDeteccionDelete.Checked = false;
        chkSGCAreaImpactoOpen.Checked = false; chkSGCAreaImpactoSave.Checked = false; chkSGCAreaImpactoDelete.Checked = false;
        chkSGCTipoPNCOpen.Checked = false; chkSGCTipoPNCSave.Checked = false; chkSGCTipoPNCDelete.Checked = false;
        chkSGCUsuarioProcesoOpen.Checked = false; chkSGCUsuarioProcesoSave.Checked = false; chkSGCUsuarioProcesoDelete.Checked = false;
        chkSGCIndicadorOpen.Checked = false; chkSGCIndicadorSave.Checked = false; chkSGCIndicadorDelete.Checked = false;
        //// Acción
        chkSGCAccionOpen.Checked = false; chkSGCAccionSave.Checked = false; chkSGCAccionDelete.Checked = false;
        chkSGCSeguimientoAccionOpen.Checked = false; chkSGCSeguimientoAccionSave.Checked = false; chkSGCSeguimientoAccionDelete.Checked = false;
        chkSGCCerrarAccionOpen.Checked = false; chkSGCCerrarAccionSave.Checked = false; chkSGCCerrarAccionDelete.Checked = false;
        chkSGCAvanceAccionOpen.Checked = false; chkSGCAvanceAccionSave.Checked = false; chkSGCAvanceAccionDelete.Checked = false;
        chkSGCAccionesParaComiteOpen.Checked = false; chkSGCAccionesParaComiteSave.Checked = false; chkSGCAccionesParaComiteDelete.Checked = false;
        //// Atributos de Calidad
        chkSGCAtributosDeCalidadOpen.Checked = false; chkSGCAtributosDeCalidadSave.Checked = false; chkSGCAtributosDeCalidadDelete.Checked = false;
        chkSGCAnalisisDeAtributosOpen.Checked = false; chkSGCAnalisisDeAtributosSave.Checked = false; chkSGCAnalisisDeAtributosDelete.Checked = false;
        #endregion
        #region Mantenimiento
        //// AusenciasMtto
        chkAusenciasMttoOpen.Checked = false; chkAusenciasMttoSave.Checked = false; chkAusenciasMttoDelete.Checked = false;
        #endregion
        #region RRHH
        //// AusenciasRRHH
        chkAusenciasRRHHOpen.Checked = false; chkAusenciasRRHHSave.Checked = false; chkAusenciasRRHHDelete.Checked = false;
        chkRRHHReporteOpen.Checked = false; chkRRHHReporteSave.Checked = false; chkRRHHReporteDelete.Checked = false;
        chkRRHHHorasNocturnasOpen.Checked = false; chkRRHHHorasNocturnasSave.Checked = false; chkRRHHHorasNocturnasDelete.Checked = false;
        //// TrabajadorRRHH
        chkTrabajadorRRHHOpen.Checked = false; chkTrabajadorRRHHSave.Checked = false; chkTrabajadorRRHHDelete.Checked = false;
        chkRRHHAsignarHorarioOpen.Checked = false; chkRRHHAsignarHorarioSave.Checked = false; chkRRHHAsignarHorarioDelete.Checked = false;
        //// RRHHEvaluacion
        chkRRHHEvaluacionOpen.Checked = false; chkRRHHEvaluacionSave.Checked = false; chkRRHHEvaluacionDelete.Checked = false;
        chkRRHHNivelOpen.Checked = false; chkRRHHNivelSave.Checked = false; chkRRHHNivelDelete.Checked = false;
        chkRRHHFactorOpen.Checked = false; chkRRHHFactorSave.Checked = false; chkRRHHFactorDelete.Checked = false;
        chkRRHHPeriodoOpen.Checked = false; chkRRHHPeriodoSave.Checked = false; chkRRHHPeriodoDelete.Checked = false;
        chkRRHHRangoOpen.Checked = false; chkRRHHRangoSave.Checked = false; chkRRHHRangoDelete.Checked = false;
        chkRRHHCargoOpen.Checked = false; chkRRHHCargoSave.Checked = false; chkRRHHCargoDelete.Checked = false;
        chkRRHHMatrizIdealOpen.Checked = false; chkRRHHMatrizIdealSave.Checked = false; chkRRHHMatrizIdealDelete.Checked = false;
        //// RRHHFormacion
        chkRRHHFormacionOpen.Checked = false; chkRRHHFormacionSave.Checked = false; chkRRHHFormacionDelete.Checked = false;
        chkRRHHFormacionConfiguracionOpen.Checked = false; chkRRHHFormacionConfiguracionSave.Checked = false; chkRRHHFormacionConfiguracionDelete.Checked = false;
        #endregion
    }
}