using Datos;
using Datos.General;
using Datos.SGC;
using Dominio.General;
using Dominio.SGC;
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

public partial class SGC_Acciones_ModificarAccion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dtAdjuntosDelHallazgo = new DataTable();
    private DataTable dtAdjuntosDelAnalisis = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Editar acciones" });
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

            if (Request.QueryString["accion"] != null)
            {
                txtCriterioDeBusqueda.Text = Request.QueryString["accion"].Substring(Request.QueryString["accion"].Length - 6).Replace("-", "");
                btnBuscarAccion_Click(this, new ImageClickEventArgs(1, 1));
            }
        }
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
            sgcAccion _accion = MetodosAccion.BuscarPorNumeroReporte(btnNumeroReporte.Text, conZupla);
            _accion.IdViaDeteccion = int.Parse(drpViaDeteccion.SelectedValue);
            _accion.Referencia = txtReferenciaHallazgo.Text;
            _accion.AnalisisDeCausa = txtAnalisisDeCausa.Text;
            //_accion.AdjuntoDelAnalisis =
            //    fupAnalisisAdjunto.HasFile ?
            //    _accion.CodigoAccion + fupAnalisisAdjunto.FileName.Substring(fupAnalisisAdjunto.FileName.LastIndexOf('.')) :
            //    (_accion.AdjuntoDelAnalisis != "" ? _accion.AdjuntoDelAnalisis : "");
            _accion.EstadoEsperado = txtEstadoEsperado.Text;
            //_accion.AccionAplicar = radAccionAplicarNoConformidad.SelectedIndex >= 0 ? radAccionAplicarNoConformidad.SelectedItem.Value : "";
            string _accionAplicar = "";
            foreach (ListItem _item in chkPNC.Items)
            {
                if (_item.Selected)
                    _accionAplicar += _item.Value + "|";
            }
            _accion.AccionAplicar = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? _accionAplicar : "";
            _accion.TipoDeCorreccion = chkPNC.Items[4].Selected && radAccionAplicarNoConformidad.SelectedIndex > -1 ? radAccionAplicarNoConformidad.SelectedValue : "";
            _accion.AccionesParaAbordarNuevosRiesgos = chkMejora.Items[0].Selected;
            _accion.TipoDeMejora = chkMejora.SelectedIndex >= 1 ? chkMejora.SelectedValue : "";
            _accion.TipoDeProyectoDeMejora = chkMejora.SelectedIndex == 1 ? drpTiposDeProyectosDeMejora.SelectedItem.Text : "";
            _accion.ValorAgregado = txtValorAgregado.Text;
            _accion.DocumentosQueAfecta = txtDocumentosQueAfecta.Text;
            _accion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);
            if(txtDescripcion.Enabled)
                _accion.DescripcionDelHallazgo = txtDescripcion.Text;

            if (MetodosAccion.Actualizar(_accion, conZupla))
            {
                //// upload de los adjuntos
                foreach (GridViewRow _adjunto in grvAdjuntosDelAnalisis.Rows)
                {
                    if (((LinkButton)_adjunto.Cells[0].Controls[1]).ToolTip == "")
                    {
                        if (((FileUpload)_adjunto.Cells[1].Controls[1]).HasFile)
                        {
                            sgcAccionAdjunto _accionAdjunto = new sgcAccionAdjunto
                            {
                                CodigoDelAdjunto = DateTime.Now.ToString("yyyyMMddHHmmssff") + ((FileUpload)_adjunto.Cells[1].Controls[1]).FileName.Substring(((FileUpload)_adjunto.Cells[1].Controls[1]).FileName.LastIndexOf('.')),
                                Descripcion = ((FileUpload)_adjunto.Cells[1].Controls[1]).FileName.Substring(0, ((FileUpload)_adjunto.Cells[1].Controls[1]).FileName.LastIndexOf('.')),
                                HallazgoAnalisis = true,
                                IdAccion = _accion.Id,
                                Adjunto = ((FileUpload)_adjunto.Cells[1].Controls[1]).FileName
                            };

                            if (MetodosAccionAdjunto.Insertar(_accionAdjunto, conZupla))
                            {
                                ((FileUpload)_adjunto.Cells[1].Controls[1]).SaveAs(
                                    Server.MapPath("~/SGC/Acciones/Adjuntos/") +
                                    _accionAdjunto.CodigoDelAdjunto);
                            }
                        }
                    }
                }


                //// borra y reinserta las acciones
                MetodosPlanAccion.BorrarPorIdAccion(_accion.Id, conZupla);
                foreach (GridViewRow _linea in grvPlanDeAccion.Rows)
                {
                    sgcPlanAccion _planAccion = new sgcPlanAccion
                    {
                        IdAccion = _accion.Id,
                        NumeroAccion = int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).Text),
                        Accion = ((TextBox)_linea.Cells[1].Controls[1]).Text,
                        Responsable = ((TextBox)_linea.Cells[2].Controls[1]).Text,
                        FechaInicio = DateTime.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text),
                        FechaFin = ((TextBox)_linea.Cells[4].Controls[1]).Text != "" ? DateTime.Parse(((TextBox)_linea.Cells[4].Controls[1]).Text) : (DateTime?)null,
                        Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                    };

                    MetodosPlanAccion.Insertar(_planAccion, conZupla);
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
            if (_accion.IdEstadoAccion == 2)
                btnGuardar.Enabled = false;
            else
                btnGuardar.Enabled = true;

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
            string[] _pnc = _accion.AccionAplicar.Split('|');
            foreach (ListItem _item in chkPNC.Items)
                _item.Selected = _pnc.Contains(_item.Value);
            radAccionAplicarNoConformidad.SelectedIndex = _accion.IdTipoAccion == 4 ?
                radAccionAplicarNoConformidad.Items.IndexOf(radAccionAplicarNoConformidad.Items.FindByValue(_accion.TipoDeCorreccion)) : -1;
            trTipoProductoNoConforme.Visible = _accion.IdTipoAccion == 4;
            txtReferenciaHallazgo.Text = _accion.Referencia;
            txtDescripcion.Text = _accion.DescripcionDelHallazgo;
            //btnDescargarAdjuntoDelHallazgo.Text = _accion.AdjuntoDelHallazgo;
            //btnDescargarAdjuntoDelHallazgo.Visible = true;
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
            //fupAnalisisAdjunto.Visible = true;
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
            grvAdjuntosDelEstadoEsperado.DataSource = dtAdjuntosDelAnalisis;
            grvAdjuntosDelEstadoEsperado.DataBind();
            txtValorAgregado.Text = _accion.ValorAgregado;
            radAccionAplicarNoConformidad.SelectedIndex = radAccionAplicarNoConformidad.Items.IndexOf(
                radAccionAplicarNoConformidad.Items.FindByText(_accion.AccionAplicar));
            txtEstadoActual.Text = _accion.EstadoActual;
            txtEstadoEsperado.Text = _accion.EstadoEsperado;
            foreach (sgcAccionAdjunto _adjunto in _adjuntosPorAccion.Where(adj => adj.HallazgoAnalisis))
            {
                dtAdjuntosDelAnalisis.Rows.Add(
                    _adjunto.Id,
                    _adjunto.Descripcion,
                    _adjunto.CodigoDelAdjunto,
                    _adjunto.Adjunto
                    );
            }
            chkMejora.SelectedIndex = _accion.TipoDeMejora != "" ? chkMejora.Items.IndexOf(chkMejora.Items.FindByValue(_accion.TipoDeMejora)) : -1;
            chkMejora.Items[0].Selected = _accion.AccionesParaAbordarNuevosRiesgos;
            chkMejora.Items[1].Selected = _accion.TipoDeMejora == "Proyecto de mejora";
            drpTiposDeProyectosDeMejora.Visible = chkMejora.Items[1].Selected;
            drpTiposDeProyectosDeMejora.SelectedIndex = _accion.TipoDeProyectoDeMejora != "" ? drpTiposDeProyectosDeMejora.Items.IndexOf(drpTiposDeProyectosDeMejora.Items.FindByValue(_accion.TipoDeProyectoDeMejora)) : -1;
            txtDocumentosQueAfecta.Text = _accion.DocumentosQueAfecta;
            tblDocumentosQueAfecta.Visible = _accion.IdTipoAccion != 4;
            txtRecursos.Text = _accion.Recursos;
            txtPartesInteresadas.Text = _accion.PartesInteresadas;

            //// adecua la interface si es preventiva/correctiva o mejora
            if (drpTipoAccion.SelectedItem.Text != "Mejora continua")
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
                        false);
                }

                grvPlanDeAccion.DataSource = dt;
                grvPlanDeAccion.DataBind();
            }

            List<sgcPlanAccion> _planDeAccion = MetodosPlanAccion.BuscarPorIdAccion(_accion.Id, conZupla);
            pnlAvanceDeAccion.Visible = _planAccion != null;
            List<sgcSeguimientoAccion> _avances = MetodosSeguimientoAccion.BuscarPorIdAccion(_accion.Id, conZupla);
            grvAvance.DataSource = _avances;
            grvAvance.DataBind();
        }
        else
        {
            txtCriterioDeBusqueda.BackColor = Color.Orange;
            grvAdjuntosDelHallazgo.DataSource = null;
            grvAdjuntosDelHallazgo.DataBind();

            grvAdjuntosDelAnalisis.DataSource = null;
            grvAdjuntosDelAnalisis.DataBind();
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
        grvAdjuntosDelHallazgo.DataSource = null;
        grvAdjuntosDelHallazgo.DataBind();
        txtAnalisisDeCausa.Text = "";
        //fupAnalisisAdjunto.Visible = true;
        //fupAnalisisAdjunto = new FileUpload { ID = "fupAnalisisAdjunto" };
        //btnDescargarAdjunto.Text = "";
        //btnDescargarAdjunto.Visible = false;
        grvAdjuntosDelAnalisis.DataSource = null;
        grvAdjuntosDelAnalisis.DataBind();
        txtValorAgregado.Text = "";
        radAccionAplicarNoConformidad.SelectedIndex = -1;
        txtEstadoActual.Text = "";
        txtEstadoEsperado.Text = "";
        grvPlanDeAccion.DataSource = null;
        grvPlanDeAccion.DataBind();
        txtDocumentosQueAfecta.Text = "";
        lblError.Text = "";
        chkMejora.SelectedIndex = -1;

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

    protected void lnkEliminarAdjuntoDelAnalisis_Click(object sender, EventArgs e)
    {
        try
        {
            MetodosAccionAdjunto.Borrar(int.Parse(((LinkButton)sender).ToolTip), conZupla);
            TableRow tr = (TableRow)((TableCell)((LinkButton)sender).Parent).Parent;
            File.Delete(Server.MapPath("~/SGC/Acciones/Adjuntos/") + ((LinkButton)tr.Cells[1].Controls[3]).ToolTip);

            lblError.Text = "Registro actualizado con éxito.";
            lblError.ForeColor = System.Drawing.Color.Green;

            txtCriterioDeBusqueda.Text = btnNumeroReporte.Text.Substring(btnNumeroReporte.Text.Length - 6).Replace("-", "");
            btnBuscarAccion_Click(btnBuscarAccion, new ImageClickEventArgs(0, 0));
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
            lblError.ForeColor = System.Drawing.Color.Red;
        }
    }

    protected void grvAdjuntosDelAnalisis_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (((LinkButton)e.Row.Cells[1].Controls[3]).ToolTip == "")
                {
                    ((LinkButton)e.Row.Cells[0].Controls[1]).Visible = false;
                    ((FileUpload)e.Row.Cells[1].Controls[1]).Visible = true;
                    ((LinkButton)e.Row.Cells[1].Controls[3]).Visible = false;
                }
                else
                {
                    ((FileUpload)e.Row.Cells[1].Controls[1]).Visible = false;
                    ((LinkButton)e.Row.Cells[1].Controls[3]).Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
            lblError.ForeColor = Color.Red;
        }
    }

    protected void grvAdjuntosDelEstadoEsperado_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (((LinkButton)e.Row.Cells[0].Controls[3]).ToolTip == "")
                {
                    ((FileUpload)e.Row.Cells[0].Controls[1]).Visible = true;
                    ((LinkButton)e.Row.Cells[0].Controls[3]).Visible = false;
                }
                else
                {
                    ((FileUpload)e.Row.Cells[0].Controls[1]).Visible = false;
                    ((LinkButton)e.Row.Cells[0].Controls[3]).Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
            lblError.ForeColor = Color.Red;
        }
    }

    protected void lnkDescargarAdjuntoDelHallazgo_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.Scheme + "://" + Request.Url.Host + (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") + "/Intranet/SGC/Acciones/Adjuntos/" + ((LinkButton)sender).ToolTip);
    }

    protected void lnkDescargarAdjuntoDelAnalisis_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.Url.Scheme + "://" + Request.Url.Host + (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") + "/Intranet/SGC/Acciones/Adjuntos/" + ((LinkButton)sender).ToolTip);
    }

    protected void lnkDescargarAdjuntoDelEstadoEsperado_Click(object sender, EventArgs e)
    {

    }

    protected void chkPNC_SelectedIndexChanged(object sender, EventArgs e)
    {
        radAccionAplicarNoConformidad.Visible = chkPNC.SelectedIndex == 4;
    }

    protected void chkMejora_SelectedIndexChanged(object sender, EventArgs e)
    {
        string _indiceSeleccionado = Request["__EVENTTARGET"].Split('$').ElementAt(3);

        if (_indiceSeleccionado == "1" && chkMejora.Items[1].Selected)
        {
            tblCamposProyectosDeMejora.Visible = drpTiposDeProyectosDeMejora.Visible = true;
            chkMejora.Items[2].Selected = false;
        }
        else if (_indiceSeleccionado == "2" && chkMejora.Items[2].Selected)
        {
            tblCamposProyectosDeMejora.Visible = drpTiposDeProyectosDeMejora.Visible = true;
            chkMejora.Items[1].Selected = false;
        }
        else if (_indiceSeleccionado == "0" && (chkMejora.Items[1].Selected || chkMejora.Items[2].Selected))
        {
            tblCamposProyectosDeMejora.Visible = drpTiposDeProyectosDeMejora.Visible = true;
        }
        else
        {
            tblCamposProyectosDeMejora.Visible = drpTiposDeProyectosDeMejora.Visible = false;
        }
    }
}