using Aplicacion.SGC;
using Datos;
using Datos.General;
using Datos.SGC;
using Dominio.General;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SGC_Acciones : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    protected ASP.General_EditarMultiplesAccionesDelSgc _editarMultiplesAccionesDelSgc;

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

        //// agregar codigo de autentuicacion
        if (!Page.IsPostBack)
        {
            List<sgcProceso> _procesos = MetodosProceso.ObtenerTodos(conZupla);
            foreach (sgcProceso _proceso in _procesos)
            {
                drpProcesos.Items.Add(new ListItem(_proceso.CodigoProceso, _proceso.Id.ToString()));
                //drpProceso.Items.Add(new ListItem(_proceso.CodigoProceso, _proceso.Id.ToString()));
            }
            drpProcesos.Items.Insert(0, "Todos");
            //drpProceso.Items.Insert(0, "Todos");

            List<sgcTipoAccion> _tipos = MetodosTipoAccion.ObtenerTodos(conZupla).Where(via => via.Calidad).ToList();
            foreach (sgcTipoAccion _tipo in _tipos)
            {
                drpTiposAcciones.Items.Add(new ListItem(_tipo.CodigoTipoAccion, _tipo.Id.ToString()));
                //drpTipoAccion.Items.Add(new ListItem(_tipo.CodigoTipoAccion, _tipo.Id.ToString()));
            }
            drpTiposAcciones.Items.Insert(0, "Todos");
            //drpTipoAccion.Items.Insert(0, "Todos");

            List<sgcEstadoAccion> _estados = MetodosEstadoAccion.ObtenerTodos(conZupla);
            foreach (sgcEstadoAccion _estado in _estados)
            {
                drpEstadosAccion.Items.Add(new ListItem(_estado.CodigoEstadoAccion, _estado.Id.ToString()));
            }
            drpEstadosAccion.Items.Insert(0, "Todos");

            List<sgcViaDeteccion> _vaDeteccions = MetodosViaDeteccion.ObtenerTodos(conZupla).Where(via => via.Calidad).ToList();
            foreach (sgcViaDeteccion _vaDeteccion in _vaDeteccions)
            {
                drpViasDeteccion.Items.Add(new ListItem(_vaDeteccion.CodigoViaDeteccion, _vaDeteccion.Id.ToString()));
                //drpViaDeteccion.Items.Add(new ListItem(_vaDeteccion.CodigoViaDeteccion, _vaDeteccion.Id.ToString()));
            }
            drpViasDeteccion.Items.Insert(0, "Todos");
            //drpViaDeteccion.Items.Insert(0, "Todos");

            EnlazarAccionesAlGrid(MetodosAccion.BuscarAccionesAbiertas(conZupla), _procesos, _estados, _vaDeteccions);
        }

        if (Request.Form["__EVENTTARGET"] != null && Request.Form["__EVENTTARGET"].Contains("btnCerrarAccion-"))
        {
            string _numeroReporteACerrar = Request.Form["__EVENTTARGET"].Substring(Request.Form["__EVENTTARGET"].IndexOf("btnCerrarAccion-") + 16);
            //CargarAccionesEnEdicion();
            CerrarAccionEnEdicion(_numeroReporteACerrar);
            modEditarAccion.Show();
        }
    }

    private void CargarAccionesEnEdicion()
    {
        if (Session["_accionesEditando"] != null)
        {
            foreach (sgcAccion _accion in (List<sgcAccion>)Session["_accionesEditando"])
            {
                ASP.General_EditarMultiplesAccionesDelSgc _editarMultiplesAccionesDelSgc = (ASP.General_EditarMultiplesAccionesDelSgc)LoadControl("../../General/EditarMultiplesAccionesDelSgc.ascx");
                Label lblNumeroReporte = (Label)_editarMultiplesAccionesDelSgc.FindControl("lblNumeroReporte");
                LinkButton btnCerrarAccion = (LinkButton)_editarMultiplesAccionesDelSgc.FindControl("btnCerrarAccion");
                lblNumeroReporte.Text = _accion.NumeroReporte;
                btnCerrarAccion.ID += "-" + _accion.NumeroReporte;
                btnCerrarAccion.ToolTip = _accion.NumeroReporte;

                PlaceHolder plaEditarMultiplesAccionesDelSgc = new PlaceHolder();
                plaEditarMultiplesAccionesDelSgc.Controls.Add(_editarMultiplesAccionesDelSgc);

                AjaxControlToolkit.TabPanel _tabAccion = new AjaxControlToolkit.TabPanel { HeaderText = _accion.NumeroReporte };
                _tabAccion.Controls.Add(plaEditarMultiplesAccionesDelSgc);
                tabAcciones.Tabs.Add(_tabAccion);
            }
        }
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        List<sgcProceso> _procesos = MetodosProceso.ObtenerTodos(conZupla);
        List<sgcEstadoAccion> _estados = MetodosEstadoAccion.ObtenerTodos(conZupla);
        List<sgcViaDeteccion> _vaDeteccions = MetodosViaDeteccion.ObtenerTodos(conZupla).Where(via => via.Calidad).ToList();

        EnlazarAccionesAlGrid(ServicioSgcAccion.FiltrarAcciones(
            drpProcesos.SelectedIndex > 0 ? int.Parse(drpProcesos.SelectedValue) : 0,
            drpTiposAcciones.SelectedIndex > 0 ? int.Parse(drpTiposAcciones.SelectedValue) : 0,
            drpEstadosAccion.SelectedIndex > 0 ? int.Parse(drpEstadosAccion.SelectedValue) : 0,
            drpViasDeteccion.SelectedIndex > 0 ? int.Parse(drpViasDeteccion.SelectedValue) : 0
            ),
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
        foreach (sgcAccion _accion in pAcciones)
        {
            dtAcciones.Rows.Add(
                _accion.Id,
                _accion.NumeroReporte,
                pProcesos.Where(pro => pro.Id == _accion.IdProceso).First().CodigoProceso,
                _accion.Fecha.ToShortDateString(),
                pViaDeteccions.Where(via => via.Id == _accion.IdViaDeteccion).First().CodigoViaDeteccion,
                pEstados.Where(est => est.Id == _accion.IdEstadoAccion).First().CodigoEstadoAccion,
                _accion.IdTipoAccion == 1 || _accion.IdTipoAccion == 2 ?
                (_accion.DescripcionDelHallazgo.Length > 80 ? _accion.DescripcionDelHallazgo.Substring(0, 70) + "..." : _accion.DescripcionDelHallazgo) :
                (_accion.IdTipoAccion == 3 ? (_accion.EstadoActual.Length > 80 ? _accion.EstadoActual.Substring(0, 70) + "..." : _accion.EstadoActual) :
                ""));
        }

        grvAcciones.DataSource = dtAcciones;
        grvAcciones.DataBind();

        lblTotalAcciones.Text = grvAcciones.Rows.Count.ToString();
    }

    protected void btnCodigo_Click(object sender, EventArgs e)
    {
        string _idAccion = ((LinkButton)sender).ToolTip;
        //MarcarLineaComoSeleccionada(_idAccion);

        //// agrega la acción seleccionada a la lista
        string _numeroReporte = ((LinkButton)sender).Text;
        sgcAccion _accion = MetodosAccion.BuscarPorNumeroReporte(_numeroReporte, conZupla);
        

        bool _accionAbierta = false;
        foreach (ListItem _item in lstAccionesEnEdicion.Items)
        {
            if (_item.Value == ((LinkButton)sender).ToolTip)
            {
                _accionAbierta = true;
            }

            ASP.General_EditarMultiplesAccionesDelSgc _editarMultiplesAccionesDelSgc = (ASP.General_EditarMultiplesAccionesDelSgc)LoadControl("../../General/EditarMultiplesAccionesDelSgc.ascx");
            Label lblNumeroReporte = (Label)_editarMultiplesAccionesDelSgc.FindControl("lblNumeroReporte");
            LinkButton btnCerrarAccion = (LinkButton)_editarMultiplesAccionesDelSgc.FindControl("btnCerrarAccion");
            lblNumeroReporte.Text = _numeroReporte;
            btnCerrarAccion.ID += "-" + _numeroReporte;
            btnCerrarAccion.ToolTip = _numeroReporte;

            //LinkButton btnCerrarAccion = new LinkButton { Text = "Cerrar", ForeColor = Color.Red };
            //btnCerrarAccion.ID += "-" + _numeroReporte;
            //btnCerrarAccion.ToolTip = _numeroReporte;
            //btnCerrarAccion.Click += btnCerrarAccion_Click;

            PlaceHolder plaEditarMultiplesAccionesDelSgc = new PlaceHolder();
            plaEditarMultiplesAccionesDelSgc.Controls.Add(_editarMultiplesAccionesDelSgc);

            AjaxControlToolkit.TabPanel _tabAccion = new AjaxControlToolkit.TabPanel { HeaderText = _item.Text };
            //_tabAccion.Controls.Add(btnCerrarAccion);
            _tabAccion.Controls.Add(plaEditarMultiplesAccionesDelSgc);
            tabAcciones.Tabs.AddAt(0, _tabAccion);
        }

        if (!_accionAbierta)
        {
            ASP.General_EditarMultiplesAccionesDelSgc _editarMultiplesAccionesDelSgc = (ASP.General_EditarMultiplesAccionesDelSgc)LoadControl("../../General/EditarMultiplesAccionesDelSgc.ascx");
            Label lblNumeroReporte = (Label)_editarMultiplesAccionesDelSgc.FindControl("lblNumeroReporte");
            LinkButton btnCerrarAccion = (LinkButton)_editarMultiplesAccionesDelSgc.FindControl("btnCerrarAccion");
            lblNumeroReporte.Text = _numeroReporte;
            btnCerrarAccion.ID += "-" + _numeroReporte;
            btnCerrarAccion.ToolTip = _numeroReporte;

            //LinkButton btnCerrarAccion = new LinkButton { Text = "Cerrar", ForeColor = Color.Red };
            //btnCerrarAccion.ID += "-" + _numeroReporte;
            //btnCerrarAccion.ToolTip = _numeroReporte;
            //btnCerrarAccion.Click += btnCerrarAccion_Click;

            PlaceHolder plaEditarMultiplesAccionesDelSgc = new PlaceHolder();
            plaEditarMultiplesAccionesDelSgc.Controls.Add(_editarMultiplesAccionesDelSgc);

            AjaxControlToolkit.TabPanel _tabAccion = new AjaxControlToolkit.TabPanel { HeaderText = _numeroReporte };
            //_tabAccion.Controls.Add(btnCerrarAccion);
            _tabAccion.Controls.Add(plaEditarMultiplesAccionesDelSgc);
            tabAcciones.Tabs.AddAt(0, _tabAccion);
            lstAccionesEnEdicion.Items.Add(new ListItem { Text = _numeroReporte, Value = _accion.Id.ToString() });
        }

        foreach (AjaxControlToolkit.TabPanel _tab in tabAcciones.Tabs)
        {
            if (_tab.HeaderText == _numeroReporte)
            {
                tabAcciones.ActiveTabIndex = tabAcciones.Tabs.IndexOf(_tab);
                break;
            }
        }
        modEditarAccion.Show();
    }

    void btnCerrarAccion_Click(object sender, EventArgs e)
    {
        CerrarAccionEnEdicion(((LinkButton)sender).ToolTip);
    }

    protected void CerrarAccionEnEdicion(string pNumeroReporteACerrar)
    {
        foreach (AjaxControlToolkit.TabPanel _tab in tabAcciones.Tabs)
        {
            if (_tab.HeaderText == pNumeroReporteACerrar)
            {
                tabAcciones.Tabs.Remove(_tab);
                break;
            }
        }

        foreach (ListItem _item in lstAccionesEnEdicion.Items)
        {
            if (_item.Text == pNumeroReporteACerrar)
            {
                lstAccionesEnEdicion.Items.Remove(_item);
                break;
            }
        }

        foreach (ListItem _item in lstAccionesEnEdicion.Items)
        {
            ASP.General_EditarMultiplesAccionesDelSgc _editarMultiplesAccionesDelSgc = (ASP.General_EditarMultiplesAccionesDelSgc)LoadControl("../../General/EditarMultiplesAccionesDelSgc.ascx");
            Label lblNumeroReporte = (Label)_editarMultiplesAccionesDelSgc.FindControl("lblNumeroReporte");
            LinkButton btnCerrarAccion = (LinkButton)_editarMultiplesAccionesDelSgc.FindControl("btnCerrarAccion");
            lblNumeroReporte.Text = _item.Text;
            btnCerrarAccion.ID += "-" + _item.Text;
            btnCerrarAccion.ToolTip = _item.Text;

            //LinkButton btnCerrarAccion = new LinkButton { Text = "Cerrar", ForeColor = Color.Red };
            //btnCerrarAccion.ID += "-" + _item.Text;
            //btnCerrarAccion.ToolTip = _item.Text;
            //btnCerrarAccion.Click += btnCerrarAccion_Click;

            PlaceHolder plaEditarMultiplesAccionesDelSgc = new PlaceHolder();
            plaEditarMultiplesAccionesDelSgc.Controls.Add(_editarMultiplesAccionesDelSgc);

            AjaxControlToolkit.TabPanel _tabAccion = new AjaxControlToolkit.TabPanel { HeaderText = _item.Text };
            //_tabAccion.Controls.Add(btnCerrarAccion);
            _tabAccion.Controls.Add(plaEditarMultiplesAccionesDelSgc);
            tabAcciones.Tabs.AddAt(0, _tabAccion);
        }

        if (tabAcciones.Tabs.Count == 0)
            modEditarAccion.Hide();
    }

    //private void ActualizarAccionesEnEdicion(List<sgcAccion> _pAccionesEditando)
    //{
    //    if (Session["_accionesEditando"] != null)
    //    {
    //        Session["_accionesEditando"] = _pAccionesEditando;
    //    }
    //    else
    //        Session.Add("_accionesEditando", _pAccionesEditando);
    //}

    //private void VerificarAccionesEnEdicion(ref List<sgcAccion> _pAccionesEditando)
    //{
        //if (Session["_accionesEditando"] != null)
        //{
        //    _pAccionesEditando = (List<sgcAccion>)Session["_accionesEditando"];
        //}
    //}

    //private void MarcarLineaComoSeleccionada(string pId)
    //{
    //    //lblId.Text = pId;
    //    foreach (GridViewRow fila in grvAcciones.Rows)
    //    {
    //        if (((LinkButton)fila.Cells[0].Controls[1]).ToolTip == pId)
    //            grvAcciones.SelectedIndex = fila.RowIndex;
    //    }
    //}

    protected void btnDescargarAdjunto_Click(object sender, EventArgs e)
    {

    }

    protected void btnAgregarAccion_Click(object sender, EventArgs e)
    {

    }

    protected void btnNumeroDeAccion_Click(object sender, EventArgs e)
    {

    }

    protected void grvPlanDeAccion_DataBound(object sender, EventArgs e)
    {

    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {

    }
}