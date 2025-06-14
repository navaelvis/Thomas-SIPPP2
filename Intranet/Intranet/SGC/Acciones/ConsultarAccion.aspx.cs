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

public partial class SGC_Acciones_ConsultarAccion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dtAdjuntosDelHallazgo = new DataTable();
    private DataTable dtAdjuntosDelAnalisis = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Consultar acciones" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SgcAccion.Substring(0, 1) == "1")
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

        if (!Page.IsPostBack)
        {
            List<sgcAreaImpacto> _areasImpacto = MetodosAreaImpacto.ObtenerTodos(conZupla).Where(are => are.AplicaAcciones).ToList();
            foreach (sgcAreaImpacto _area in _areasImpacto)
            {
                drpAreaImpacto.Items.Add(new ListItem(_area.CodigoAreaImpacto, _area.Id.ToString()));
            }
            drpAreaImpacto.Items.Insert(0, "Seleccione...");
 
            List<sgcProceso> _procesos = MetodosProceso.ObtenerTodos(conZupla);
            foreach (sgcProceso _proceso in _procesos)
            {
                drpProceso.Items.Add(new ListItem(_proceso.CodigoProceso, _proceso.Id.ToString()));
            }
            drpProceso.Items.Insert(0, "Todos");

            List<sgcTipoAccion> _tipos = MetodosTipoAccion.ObtenerTodos(conZupla).Where(via => via.Calidad).ToList();
            foreach (sgcTipoAccion _tipo in _tipos)
            {
                drpTipoAccion.Items.Add(new ListItem(_tipo.CodigoTipoAccion, _tipo.Id.ToString()));
            }
            drpTipoAccion.Items.Insert(0, "Seleccione...");

            List<sgcViaDeteccion> _vaDeteccions = MetodosViaDeteccion.ObtenerTodos(conZupla).Where(via => via.Calidad).ToList();
            foreach (sgcViaDeteccion _vaDeteccion in _vaDeteccions)
            {
                drpViaDeteccion.Items.Add(new ListItem(_vaDeteccion.CodigoViaDeteccion, _vaDeteccion.Id.ToString()));
            }
            drpViaDeteccion.Items.Insert(0, "Seleccione...");
            
            List<sgcTipoProductoNoConforme> _tiposPNC = MetodosTipoProductoNoConforme.ObtenerTodos(conZupla);
            foreach (sgcTipoProductoNoConforme _tipo in _tiposPNC)
            {
                radTipoProductoNoConforme.Items.Add(new ListItem("&nbsp;&nbsp;&nbsp;" + _tipo.CodigoTipoProductoNoConforme, _tipo.Id.ToString()));
            }
        }

        dtAdjuntosDelHallazgo.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("descripcion"),
            new DataColumn("codigoDelAdjunto"),
            new DataColumn("adjunto")
        });

        dtAdjuntosDelAnalisis.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("descripcion"),
            new DataColumn("codigoDelAdjunto"),
            new DataColumn("adjunto")
        });
    }

    private bool EsValidoElFormulario()
    {
        return
            (drpProceso.SelectedIndex > 0 &&
            txtPersonaQueDetecta.Text != "" &&
            txtFecha.Text != "" &&
            drpViaDeteccion.SelectedIndex > 0 &&
            drpAreaImpacto.SelectedIndex > 0 &&
            drpTipoAccion.SelectedIndex > 0 &&
            txtDescripcion.Text != "") ? true : false;
    }

    protected void btnBuscarAccion_Click(object sender, ImageClickEventArgs e)
    {
        sgcAccion _accion = MetodosAccion.BuscarPorAnoCorrelativo(txtCriterioDeBusqueda.Text.Substring(0, 2) + "-" + txtCriterioDeBusqueda.Text.Substring(2), conZupla);

        if (_accion != null)
        {
            List<sgcAccionAdjunto> _adjuntosPorAccion = MetodosAccionAdjunto.BuscarPorIdAccion(_accion.Id, conZupla);
            txtCriterioDeBusqueda.Text = "";
            txtCriterioDeBusqueda.Visible = false;
            btnBuscarAccion.Visible = false;

            btnNumeroReporte.Text = _accion.NumeroReporte;
            btnNumeroReporte.Visible = true;

            lblId.Text = _accion.Id.ToString();
            drpProceso.SelectedIndex = drpProceso.Items.IndexOf(drpProceso.Items.FindByValue(_accion.IdProceso.ToString()));
            txtPersonaQueDetecta.Text = _accion.PersonaQueDetecta;
            txtFecha.Text = _accion.Fecha.ToShortDateString();
            drpTipoAccion.SelectedIndex = drpTipoAccion.Items.IndexOf(drpTipoAccion.Items.FindByValue(_accion.IdTipoAccion.ToString()));
            drpViaDeteccion.SelectedIndex = drpViaDeteccion.Items.IndexOf(drpViaDeteccion.Items.FindByValue(_accion.IdViaDeteccion.ToString()));
            drpAreaImpacto.SelectedIndex = drpAreaImpacto.Items.IndexOf(drpAreaImpacto.Items.FindByValue(_accion.IdAreaQueImpacta.ToString()));
            radTipoProductoNoConforme.SelectedIndex = radTipoProductoNoConforme.Items.IndexOf(radTipoProductoNoConforme.Items.FindByValue(_accion.IdTipoProductoNoConforme.ToString()));
            trTipoProductoNoConforme.Visible = _accion.IdTipoAccion == 4;
            txtDescripcion.Text = _accion.DescripcionDelHallazgo;
            //lnkDescargarAdjuntoDelHallazgo.Text = _accion.AdjuntoDelHallazgo;
            //lnkDescargarAdjuntoDelHallazgo.Visible = true;
            txtAnalisisDeCausa.Text = _accion.AnalisisDeCausa;
            //fupAnalisisAdjunto.Visible = _accion.AdjuntoDelAnalisis == "" ? true : false;
            //btnDescargarAdjunto.Text = _accion.AdjuntoDelAnalisis;
            //btnDescargarAdjunto.Visible = true;
            txtValorAgregado.Text = _accion.ValorAgregado;
            string[] _pnc = _accion.AccionAplicar.Split('|');
            foreach (ListItem _item in chkPNC.Items)
                _item.Selected = _pnc.Contains(_item.Value);
            radAccionAplicarNoConformidad.SelectedIndex = _accion.IdTipoAccion == 4 ?
                radAccionAplicarNoConformidad.Items.IndexOf(radAccionAplicarNoConformidad.Items.FindByValue(_accion.TipoDeCorreccion)) : -1;
            //radAccionAplicarNoConformidad.SelectedIndex = radAccionAplicarNoConformidad.Items.IndexOf(
            //    radAccionAplicarNoConformidad.Items.FindByText(_accion.AccionAplicar));
            //radAccionAplicarNoConformidad.SelectedIndex = _accion.IdTipoAccion == 4 ?
            //    radAccionAplicarNoConformidad.Items.IndexOf(radAccionAplicarNoConformidad.Items.FindByValue(_accion.AccionAplicar)) : -1;
            txtEstadoActual.Text = _accion.EstadoActual;
            txtEstadoEsperado.Text = _accion.EstadoEsperado;
            txtDocumentosQueAfecta.Text = _accion.DocumentosQueAfecta;
            tblDocumentosQueAfecta.Visible = _accion.IdTipoAccion != 4;

            foreach (sgcAccionAdjunto _adjunto in _adjuntosPorAccion.Where(adj => !adj.HallazgoAnalisis))
            {
                dtAdjuntosDelHallazgo.Rows.Add(
                    _adjunto.Id,
                    _adjunto.Descripcion,
                    _adjunto.CodigoDelAdjunto,
                    _adjunto.Adjunto
                    );
            }
            grvAdjuntosDelHallazgo.DataSource = dtAdjuntosDelHallazgo;
            grvAdjuntosDelHallazgo.DataBind();
            txtAnalisisDeCausa.Text = _accion.AnalisisDeCausa;
            //fupAnalisisAdjunto.Visible = _accion.AdjuntoDelAnalisis == "" ? true : false;
            //btnDescargarAdjunto.Text = _accion.AdjuntoDelAnalisis;
            //btnDescargarAdjunto.Visible = true;
            foreach (sgcAccionAdjunto _adjunto in _adjuntosPorAccion.Where(adj => adj.HallazgoAnalisis))
            {
                dtAdjuntosDelAnalisis.Rows.Add(
                    _adjunto.Id,
                    _adjunto.Descripcion,
                    _adjunto.CodigoDelAdjunto,
                    _adjunto.Adjunto
                    );
            }
            dtAdjuntosDelAnalisis.Rows.Add(null, null);
            grvAdjuntosDelAnalisis.DataSource = dtAdjuntosDelAnalisis;
            grvAdjuntosDelAnalisis.DataBind();

            //// adecua la interface si es preventiva/correctiva o mejora
            if (drpTipoAccion.SelectedItem.Text != "Mejora")
            {
                trDatosPreventivaCorrectiva.Visible = true;
                trDatosMejora.Visible = false;
            }
            else
            {
                trDatosPreventivaCorrectiva.Visible = false;
                trDatosMejora.Visible = true;
            }

            //// carga el plan de acción asociado
            List<sgcPlanAccion> _planAccion = MetodosPlanAccion.BuscarPorIdAccion(_accion.Id, conZupla);
            if(_planAccion.Count > 0)
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("id"),
                    new DataColumn("numeroAccion"),
                    new DataColumn("accion"),
                    new DataColumn("responsable"),
                    new DataColumn("fechaInicio"),
                    new DataColumn("fechaFin"),
                    new DataColumn("editable")
                });
                foreach (sgcPlanAccion _acc in _planAccion)
                {
                    dt.Rows.Add(
                        _acc.Id,
                        _acc.NumeroAccion,
                        _acc.Accion,
                        _acc.Responsable,
                        _acc.FechaInicio,
                        _acc.FechaFin,
                        true);
                }

                grvPlanDeAccion.DataSource = dt;
                grvPlanDeAccion.DataBind();
            }
        }
        else
        {
            txtCriterioDeBusqueda.BackColor = Color.Orange;
        }
    }

    protected void btnNumeroReporte_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();

        txtCriterioDeBusqueda.Visible = true;
        btnBuscarAccion.Visible = true;

        btnNumeroReporte.Text = "";
        btnNumeroReporte.Visible = false;
    }

    private void LimpiarFormulario()
    {
        drpProceso.SelectedIndex = 0;
        txtPersonaQueDetecta.Text = "";
        txtFecha.Text = "";
        drpViaDeteccion.SelectedIndex = 0;
        drpAreaImpacto.SelectedIndex = 0;
        drpTipoAccion.SelectedIndex = 0;
        radAccionAplicarNoConformidad.SelectedIndex = -1;
        txtDescripcion.Text = "";
        //btnDescargarAdjuntoDelHallazgo.Text = "";
        //btnDescargarAdjuntoDelHallazgo.Visible = false;
        txtAnalisisDeCausa.Text = "";
        //fupAnalisisAdjunto.Visible = true;
        //fupAnalisisAdjunto = new FileUpload { ID = "fupAnalisisAdjunto" };
        //btnDescargarAdjunto.Text = "";
        //btnDescargarAdjunto.Visible = false;
        txtValorAgregado.Text = "";
        radAccionAplicarNoConformidad.SelectedIndex = -1;
        txtEstadoActual.Text = "";
        txtEstadoEsperado.Text = "";
        grvPlanDeAccion.DataSource = null;
        grvPlanDeAccion.DataBind();
        txtDocumentosQueAfecta.Text = "";
        lblError.Text = "";

        txtCriterioDeBusqueda.BackColor = Color.White;
        txtCriterioDeBusqueda.Focus();
    }

    protected void grvPlanDeAccion_DataBound(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvPlanDeAccion.Rows)
            _linea.Enabled = ((TextBox)_linea.Cells[5].Controls[1]).Text == "True" ? true : false;
    }

    protected void btnNumeroDeAccion_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("id"),
                    new DataColumn("numeroAccion"),
                    new DataColumn("accion"),
                    new DataColumn("responsable"),
                    new DataColumn("fechaInicio"),
                    new DataColumn("fechaFin"),
                    new DataColumn("editable")
                });
        int i = 1;
        foreach (GridViewRow _linea in grvPlanDeAccion.Rows)
        {
            if (((LinkButton)sender).Text != ((LinkButton)_linea.Cells[0].Controls[1]).Text)
            {
                dt.Rows.Add(
                    _linea.Cells[0].ToolTip,
                    i,
                    ((TextBox)_linea.Cells[1].Controls[1]).Text,
                    ((TextBox)_linea.Cells[2].Controls[1]).Text,
                    ((TextBox)_linea.Cells[3].Controls[1]).Text,
                    ((TextBox)_linea.Cells[4].Controls[1]).Text,
                    _linea.Enabled);
                i++;
            }
        }

        grvPlanDeAccion.DataSource = dt;
        grvPlanDeAccion.DataBind();
    }

    //protected void btnDescargarAdjunto_Click(object sender, EventArgs e)
    //{
    //    Response.Redirect(Request.Url.Scheme + "://" + Request.Url.Host + (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") + "/Intranet/SGC/Acciones/Adjuntos/" + ((LinkButton)sender).Text);
    //}

    //protected void btnDescargarAdjuntoDelHallazgo_Click(object sender, EventArgs e)
    //{
    //    Response.Redirect(Request.Url.Scheme + "://" + Request.Url.Host + (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") + "/Intranet/SGC/Acciones/Adjuntos/" + ((LinkButton)sender).Text);
    //}

    protected void lnkDescargarAdjuntoDelHallazgo_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.Scheme + "://" + Request.Url.Host + (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") + "/Intranet/SGC/Acciones/Adjuntos/" + ((LinkButton)sender).ToolTip);
    }

    protected void lnkDescargarAdjuntoDelAnalisis_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.Scheme + "://" + Request.Url.Host + (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") + "/Intranet/SGC/Acciones/Adjuntos/" + ((LinkButton)sender).ToolTip);
    }

    protected void chkPNC_SelectedIndexChanged(object sender, EventArgs e)
    {
        radAccionAplicarNoConformidad.Visible = chkPNC.SelectedIndex == 4;
    }
}