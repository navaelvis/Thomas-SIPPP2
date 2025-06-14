using Aplicacion.SGC;
using Datos;
using Datos.General;
using Datos.SGC;
using Dominio.General;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SGC_Acciones_AccionesParaComite : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Seguimiento de acciones" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SgcSeguimientoAccion.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        if (!IsPostBack)
        {
            List<sgcProceso> _procesos = MetodosProceso.ObtenerTodos(conZupla);
            foreach (sgcProceso _proceso in _procesos)
            {
                drpProcesos.Items.Add(new ListItem(_proceso.CodigoProceso, _proceso.Id.ToString()));
            }
            drpProcesos.Items.Insert(0, "Todos");

            txtFecha.Text = DateTime.Now.ToShortDateString();
        }
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        List<sgcProceso> _procesos = MetodosProceso.ObtenerTodos(conZupla);
        List<sgcEstadoAccion> _estados = MetodosEstadoAccion.ObtenerTodos(conZupla);
        List<sgcViaDeteccion> _vaDeteccions = MetodosViaDeteccion.ObtenerTodos(conZupla).Where(via => via.Calidad).ToList();

        EnlazarAccionesAlGrid(ServicioSgcAccion.FiltrarAcciones(
            drpProcesos.SelectedIndex > 0 ? int.Parse(drpProcesos.SelectedValue) : 0, 0, 0, 0),
            _procesos, _estados, _vaDeteccions);
    }

    private void EnlazarAccionesAlGrid(List<sgcAccion> pAcciones, List<sgcProceso> pProcesos, List<sgcEstadoAccion> pEstados, List<sgcViaDeteccion> pViaDeteccions)
    {
        DataTable dtAcciones = new DataTable();
        dtAcciones.Columns.Add("id");
        dtAcciones.Columns.Add("codigoAccion");
        dtAcciones.Columns.Add("proceso");
        dtAcciones.Columns.Add("fecha");
        dtAcciones.Columns.Add("ViaDeteccion");
        dtAcciones.Columns.Add("estado");
        dtAcciones.Columns.Add("descripcion");
        dtAcciones.Columns.Add("porcentaje");
        dtAcciones.Columns.Add("extensionFechaFin");
        dtAcciones.Columns.Add("postBackURL");
        dtAcciones.Columns.Add("fechaDeCierre");

        foreach (sgcAccion _accion in pAcciones
                                    .Where(acc => (acc.Fecha <= DateTime.Parse(txtFecha.Text)) &&
                                    (!acc.FechaCierre.HasValue || DateTime.Parse(acc.FechaCierre.Value.ToShortDateString()) > DateTime.Parse(txtFecha.Text))))
        {
            List<sgcSeguimientoAccion> _avanceAccion = MetodosSeguimientoAccion.BuscarPorIdAccion(_accion.Id, conZupla);
            List<sgcPlanAccion> _planDeAccion = MetodosPlanAccion.BuscarPorIdAccion(_accion.Id, conZupla);

            var _id = _accion.Id;
            var _numeroDeReporte = _accion.NumeroReporte;
            var _proceso = pProcesos.Where(pro => pro.Id == _accion.IdProceso).First().CodigoProceso;
            var _fecha = _accion.Fecha.ToShortDateString();
            var _viaDeDeteccion = pViaDeteccions.Where(via => via.Id == _accion.IdViaDeteccion).First().CodigoViaDeteccion;
            var _estado = _accion.IdEstadoAccion == 3 ? "Pausada" : "";
            var _referencia = _accion.Referencia;
            var _procentaje = _avanceAccion.Count > 0 && _avanceAccion.Any(ava => ava.Fecha <= DateTime.Parse(txtFecha.Text)) ? _avanceAccion.OrderByDescending(ava => ava.PorcentajeDeAvance).First(ava => ava.Fecha <= DateTime.Parse(txtFecha.Text)).PorcentajeDeAvance.ToString() : "";
            //var _procentaje = _avanceAccion.Count > 0 ? _avanceAccion.OrderByDescending(ava => ava.PorcentajeDeAvance).First().PorcentajeDeAvance.ToString() : "";
            var _extensionDeFechaFin = _avanceAccion.Any(ava => ava.IdAccion == _accion.Id && ava.ExtensionDeFechaFin.HasValue) ? _avanceAccion.Where(ava => ava.IdAccion == _accion.Id && ava.ExtensionDeFechaFin.HasValue).OrderByDescending(ava => ava.ExtensionDeFechaFin.Value).First().ExtensionDeFechaFin.Value.ToShortDateString() :
                    (_planDeAccion.Any(pla => pla.IdAccion == _accion.Id && pla.FechaFin.HasValue) ?_planDeAccion.Where(pla => pla.IdAccion == _accion.Id && pla.FechaFin.HasValue).OrderByDescending(pla => pla.FechaFin.Value).First().FechaFin.Value.ToShortDateString() : "");
            //var _postBackURL = "http://localhost/Intranet/SGC/Acciones/ModificarAccion.aspx?accion=" + _accion.NumeroReporte;
            var _postBackURL = "https://intranet.zupla.com.ve/Intranet/SGC/Acciones/ModificarAccion.aspx?accion=" + _accion.NumeroReporte;
            var _fechaDeCierre = _planDeAccion.Count > 0 && _planDeAccion.Any(pla => pla.FechaFin.HasValue) ?
                _planDeAccion.OrderByDescending(pla => pla.FechaFin.Value).First().FechaFin.Value.ToShortDateString() : "";

            dtAcciones.Rows.Add(
                _id, _numeroDeReporte, _proceso, _fecha, _viaDeDeteccion, _estado, _referencia, _procentaje, _accion.IdEstadoAccion == 3 ? "Pausada" : _extensionDeFechaFin,
                _postBackURL, _fechaDeCierre
                );
        }

        grvAcciones.DataSource = dtAcciones;
        grvAcciones.DataBind();

        //lblTotalAcciones.Text = grvAcciones.Rows.Count.ToString();
        lblNumeroTotalDeAcciones.Text = grvAcciones.Rows.Count.ToString();

        List<sgcTipoAccion> _tiposDeAccion = MetodosTipoAccion.ObtenerTodos(conZupla);
        foreach (sgcTipoAccion _tipo in _tiposDeAccion.Where(tip => tip.Calidad && tip.Activo))
        {
            tcTotalPorTiposDeAcciones.Controls.Add(
                new LiteralControl
                {
                    Text = "&nbsp;" + _tipo.CodigoTipoAccion + ": <b>" +
                            pAcciones.Where(acc => (acc.Fecha <= DateTime.Parse(txtFecha.Text)) &&
                            (!acc.FechaCierre.HasValue || DateTime.Parse(acc.FechaCierre.Value.ToShortDateString()) > DateTime.Parse(txtFecha.Text))).Count(acc => acc.IdTipoAccion == _tipo.Id) + "</b>" + "<br />"
                });
        }
    }
}