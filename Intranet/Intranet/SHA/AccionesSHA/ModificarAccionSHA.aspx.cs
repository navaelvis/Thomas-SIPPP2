using Datos;
using Datos.General;
using Datos.SHA;
using Dominio.General;
using Dominio.SGC;
using Dominio.SHA;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SHA_Acciones_ModificarAccionSHA : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dtAdjuntosDelHallazgo = new DataTable();
    private DataTable dtAdjuntosDelAnalisis = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SHA";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Editar acciones SHA" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SgcAccion.Substring(1, 1) == "1")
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
            List<shaAreaImpacto> _areasImpacto = Datos.SHA.MetodosAreaImpacto.ObtenerTodos(conZupla);
            foreach (shaAreaImpacto _area in _areasImpacto)
            {
                drpProceso.Items.Add(new ListItem(_area.CodigoAreaImpacto, _area.Id.ToString()));
            }
            drpProceso.Items.Insert(0, "Seleccione...");

            List<sgcViaDeteccion> _vaDeteccions = Datos.SGC.MetodosViaDeteccion.ObtenerTodos(conZupla).Where(via => via.Activa && via.SHA).ToList();
            foreach (sgcViaDeteccion _vaDeteccion in _vaDeteccions)
            {
                drpViaDeteccion.Items.Add(new ListItem(_vaDeteccion.CodigoViaDeteccion, _vaDeteccion.Id.ToString()));
            }
            drpViaDeteccion.Items.Insert(0, "Seleccione...");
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
    
    protected void btnAgregarAccion_Click(object sender, EventArgs e)
    {
        DataTable dtAcciones = new DataTable();
        dtAcciones.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("numeroAccion"),
            new DataColumn("accion"),
            new DataColumn("responsable"),
            new DataColumn("fechaInicio"),
            new DataColumn("fechaFin"),
            new DataColumn("editable")
        });
        foreach (GridViewRow _linea in grvPlanDeAccion.Rows)
        {
            dtAcciones.Rows.Add(
                _linea.Cells[0].ToolTip,
                ((LinkButton)_linea.Cells[0].Controls[1]).Text,
                ((TextBox)_linea.Cells[1].Controls[1]).Text,
                ((TextBox)_linea.Cells[2].Controls[1]).Text,
                ((TextBox)_linea.Cells[3].Controls[1]).Text,
                ((TextBox)_linea.Cells[4].Controls[1]).Text,
                ((TextBox)_linea.Cells[4].Controls[1]).Text == "True" ? true : false);
        }
        dtAcciones.Rows.Add(null, dtAcciones.Rows.Count + 1, null, null, null, null, true);
        grvPlanDeAccion.DataSource = dtAcciones;
        grvPlanDeAccion.DataBind();
    }
    
    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.SgcAccion.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        try
        {
            shaAccionSHA _accion = MetodosAccionSHA.BuscarPorNumeroReporte(btnNumeroReporte.Text, conZupla);
            _accion.IdViaDeteccion = int.Parse(drpViaDeteccion.SelectedValue);
            _accion.LugarEspecifico = txtLugarEspecifico.Text;
            _accion.Referencia = txtReferencia.Text;
            _accion.SituacionDetectada = txtSituacionDetectada.Text;
            _accion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);
            
            if (MetodosAccionSHA.Actualizar(_accion, conZupla))
            {
                //// borra y reinserta las acciones
                MetodosPlanAccionSHA.BorrarPorIdAccion(_accion.Id, conZupla);
                foreach (GridViewRow _linea in grvPlanDeAccion.Rows)
                {
                    shaPlanAccion _planAccion = new shaPlanAccion
                    {
                        IdAccion = _accion.Id,
                        NumeroAccion = int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).Text),
                        Accion = ((TextBox)_linea.Cells[1].Controls[1]).Text,
                        Responsable = ((TextBox)_linea.Cells[2].Controls[1]).Text,
                        FechaInicio = DateTime.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text),
                        FechaFin = ((TextBox)_linea.Cells[4].Controls[1]).Text != "" ? DateTime.Parse(((TextBox)_linea.Cells[4].Controls[1]).Text) : (DateTime?)null,
                        Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                    };

                    MetodosPlanAccionSHA.Insertar(_planAccion, conZupla);
                }

                lblError.Text = "Registro actualizado con éxito.";
                lblError.ForeColor = System.Drawing.Color.Green;

                btnNumeroReporte.Text = _accion.NumeroReporte;
                txtCriterioDeBusqueda.Text = btnNumeroReporte.Text.Substring(btnNumeroReporte.Text.Length - 6).Replace("-", "");
                btnBuscarAccion_Click(btnBuscarAccion, new ImageClickEventArgs(0, 0));
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
            lblError.ForeColor = System.Drawing.Color.Red;
        }
    }

    private bool EsValidoElFormulario()
    {
        return
            drpProceso.SelectedIndex > 0 &&
            txtPersonaQueDetecta.Text != "" &&
            txtFecha.Text != "" &&
            drpViaDeteccion.SelectedIndex > 0 &&
            //drpAreaImpacto.SelectedIndex > 0 &&
            //drpTipoAccion.SelectedIndex > 0 &&
            (txtLugarEspecifico.Text != "" && txtSituacionDetectada.Text != "");
            //txtDescripcion.Text != "") ? true : false;
    }
    
    protected void btnBuscarAccion_Click(object sender, ImageClickEventArgs e)
    {
        shaAccionSHA _accion = MetodosAccionSHA.BuscarPorAnoCorrelativo(txtCriterioDeBusqueda.Text.Substring(0, 2) + "-" + txtCriterioDeBusqueda.Text.Substring(2), conZupla);

        //if (_accion != null && _accion.IdEstadoAccion != 2)
        if (_accion != null)
        {
            //List<shaAccionSHAAdjunto> _adjuntosPorAccion = MetodosAccionAdjunto.BuscarPorIdAccion(_accion.Id, conZupla);
            txtCriterioDeBusqueda.Text = "";
            txtCriterioDeBusqueda.Visible = false;
            btnBuscarAccion.Visible = false;

            btnNumeroReporte.Text = _accion.NumeroReporte;
            btnNumeroReporte.Visible = true;

            lblId.Text = _accion.Id.ToString();
            drpProceso.SelectedIndex = drpProceso.Items.IndexOf(drpProceso.Items.FindByValue(_accion.IdProceso.ToString()));
            txtPersonaQueDetecta.Text = _accion.PersonaQueDetecta;
            txtFecha.Text = _accion.Fecha.ToShortDateString();
            drpViaDeteccion.SelectedIndex = drpViaDeteccion.Items.IndexOf(drpViaDeteccion.Items.FindByValue(_accion.IdViaDeteccion.ToString()));
            txtReferencia.Text = _accion.Referencia;
            txtLugarEspecifico.Text = _accion.LugarEspecifico;
            txtSituacionDetectada.Text = _accion.SituacionDetectada;
            
            //// carga el plan de acción asociado
            List<shaPlanAccion> _planAccion = MetodosPlanAccionSHA.BuscarPorIdAccion(_accion.Id, conZupla);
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
                foreach (shaPlanAccion _acc in _planAccion)
                {
                    dt.Rows.Add(
                        _acc.Id,
                        _acc.NumeroAccion,
                        _acc.Accion,
                        _acc.Responsable,
                        _acc.FechaInicio,
                        _acc.FechaFin,
                        false);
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
        txtLugarEspecifico.Text = "";
        txtReferencia.Text = "";
        txtSituacionDetectada.Text = "";
        grvPlanDeAccion.DataSource = null;
        grvPlanDeAccion.DataBind();
        lblError.Text = "";

        txtCriterioDeBusqueda.BackColor = Color.White;
        txtCriterioDeBusqueda.Focus();
    }

    protected void grvPlanDeAccion_DataBound(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvPlanDeAccion.Rows)
        {
            //_linea.Enabled = ((TextBox)_linea.Cells[5].Controls[1]).Text == "True" ? true : false;
            if (((TextBox)_linea.Cells[5].Controls[1]).Text == "False")
            {
                //((LinkButton)_linea.Cells[0].Controls[1]).Enabled = false;
                //((TextBox)_linea.Cells[1].Controls[1]).Enabled = false;
                //((TextBox)_linea.Cells[2].Controls[1]).Enabled = false;
                //((TextBox)_linea.Cells[3].Controls[1]).Enabled = false;
                ((TextBox)_linea.Cells[4].Controls[1]).Enabled = false;
            }
            else
            {
                ((LinkButton)_linea.Cells[0].Controls[1]).Enabled = true;
                ((TextBox)_linea.Cells[1].Controls[1]).Enabled = true;
                ((TextBox)_linea.Cells[2].Controls[1]).Enabled = true;
                ((TextBox)_linea.Cells[3].Controls[1]).Enabled = true;
                ((TextBox)_linea.Cells[4].Controls[1]).Enabled = true;
            }
        }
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
}