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

public partial class SGC_Acciones_CrearAccion : Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dtAdjuntosDelHallazgo = new DataTable();
    private DataTable dtAdjuntosDelAnalisis = new DataTable();
    private DataTable dtAdjuntosDelEstadoEsperado = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Crear acción" });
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

        dtAdjuntosDelHallazgo.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("descripcion"),
            new DataColumn("codigoDelAdjunto"),
            new DataColumn("adjunto"),
            new DataColumn("path")
        });

        dtAdjuntosDelAnalisis.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("descripcion"),
            new DataColumn("codigoDelAdjunto"),
            new DataColumn("adjunto"),
            new DataColumn("path")
        });

        dtAdjuntosDelEstadoEsperado.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("descripcion"),
            new DataColumn("codigoDelAdjunto"),
            new DataColumn("adjunto"),
            new DataColumn("path")
        });

        if (!Page.IsPostBack)
        {
            txtFecha.Text = DateTime.Now.ToShortDateString();

            dtAdjuntosDelHallazgo.Rows.Add(null, null);
            grvAdjuntosDelHallazgo.DataSource = dtAdjuntosDelHallazgo;
            grvAdjuntosDelHallazgo.DataBind();

            dtAdjuntosDelAnalisis.Rows.Add(null, null);
            grvAdjuntosDelAnalisis.DataSource = dtAdjuntosDelAnalisis;
            grvAdjuntosDelAnalisis.DataBind();

            dtAdjuntosDelEstadoEsperado.Rows.Add(null, null);
            grvAdjuntosDelEstadoEsperado.DataSource = dtAdjuntosDelEstadoEsperado;
            grvAdjuntosDelEstadoEsperado.DataBind();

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
            foreach (sgcTipoAccion _tipo in _tipos.Where(tip => tip.Activo))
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
            new DataColumn("fechaFin")
        });
        foreach (GridViewRow _linea in grvPlanDeAccion.Rows)
        {
            dtAcciones.Rows.Add(
                _linea.Cells[0].ToolTip,
                ((LinkButton)_linea.Cells[0].Controls[1]).Text,
                ((TextBox)_linea.Cells[1].Controls[1]).Text,
                ((TextBox)_linea.Cells[2].Controls[1]).Text,
                ((TextBox)_linea.Cells[3].Controls[1]).Text,
                ((TextBox)_linea.Cells[4].Controls[1]).Text);
        }
        dtAcciones.Rows.Add(null, dtAcciones.Rows.Count + 1, null, null, null);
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

        if (EsValidoElFormulario())
        {
            string _codigoAccion = DateTime.Now.ToString("yyyyMMddHHmmssff");

            try
            {
                int _correlativo = MetodosAccion.SiguienteCorrelativo(DateTime.Parse(txtFecha.Text).Year, conZupla) + 1;
                var _abreviadoDeProceso = MetodosProceso.Buscar(int.Parse(drpProceso.SelectedValue), conZupla).Abreviado;
                string _codigoTipoDeAccion = "";
                switch (drpTipoAccion.SelectedValue)
                {
                    case "1":
                        _codigoTipoDeAccion = "AC";
                        break;
                    case "2":
                        _codigoTipoDeAccion = "AP";
                        break;
                    case "3":
                        _codigoTipoDeAccion = "M";
                        break;
                    case "4":
                        _codigoTipoDeAccion = "PNC";
                        break;
                    default:
                        break;
                }

                sgcAccion _accion;

                if (drpTipoAccion.SelectedItem.Text == "Mejora continua")
                {
                    if (chkMejora.SelectedValue == "Proyecto de mejora")
                        _codigoTipoDeAccion = "PM";
                    else if (chkMejora.SelectedValue == "Proyecto de innovación")
                        _codigoTipoDeAccion = "PI";
                }

                if (lblCodigo.Text != "")
                {
                    
                    _accion = MetodosAccion.BuscarPorNumeroReporte(lblCodigo.Text, conZupla);
                    _accion.IdEstadoAccion = 1;
                    _accion.CodigoAccion = _codigoAccion;
                    _accion.NumeroReporte = "C" + "-" + _codigoTipoDeAccion + "-" + _abreviadoDeProceso + DateTime.Now.ToString("yy") + "-" + string.Format("{0:000}", _correlativo);
                    _accion.IdProceso = int.Parse(drpProceso.SelectedValue);
                    _accion.PersonaQueDetecta = txtPersonaQueDetecta.Text;
                    _accion.Fecha = DateTime.Parse(txtFecha.Text);
                    _accion.IdViaDeteccion = int.Parse(drpViaDeteccion.SelectedValue);
                    _accion.IdAreaQueImpacta = int.Parse(drpAreaImpacto.SelectedValue);
                    _accion.IdTipoAccion = int.Parse(drpTipoAccion.SelectedValue);
                    _accion.DescripcionDelHallazgo = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? txtDescripcion.Text : "";
                    //_accion.AdjuntoDelHallazgo = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? (fupDescripcionHallazgo.HasFile ? _codigoAccion + fupDescripcionHallazgo.FileName.Substring(fupDescripcionHallazgo.FileName.LastIndexOf('.')) : "") : "";
                    _accion.AnalisisDeCausa = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? txtAnalisisDeCausa.Text : "";
                    //_accion.AdjuntoDelAnalisis = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? (fupAnalisisAdjunto.HasFile ? _codigoAccion + fupAnalisisAdjunto.FileName.Substring(fupAnalisisAdjunto.FileName.LastIndexOf('.')) : "") : "";
                    //_accion.AccionAplicar = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? (radAccionAplicarNoConformidad.SelectedIndex >= 0 ? radAccionAplicarNoConformidad.SelectedItem.Value : "") : "";

                    string _accionAplicar = "";
                    foreach (ListItem _item in chkPNC.Items)
                    {
                        if (_item.Selected)
                            _accionAplicar += _item.Value + "|";
                    }
                    _accion.AccionAplicar = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? _accionAplicar : "";
                    _accion.ValorAgregado = txtValorAgregado.Text;
                    _accion.DocumentosQueAfecta = txtDocumentosQueAfecta.Text;
                    _accion.Correlativo = _correlativo;
                    _accion.EstadoActual = drpTipoAccion.SelectedItem.Text == "Mejora continua" ? txtEstadoActual.Text : "";
                    _accion.EstadoEsperado = drpTipoAccion.SelectedItem.Text == "Mejora continua" ? txtEstadoEsperado.Text : "";
                    _accion.IdTipoProductoNoConforme = drpTipoAccion.SelectedItem.Text == "PNC" ? int.Parse(radTipoProductoNoConforme.SelectedValue) : (int?)null;
                    _accion.Referencia = txtReferenciaHallazgo.Text;
                    _accion.TipoDeCorreccion = chkPNC.Items[4].Selected && radAccionAplicarNoConformidad.SelectedIndex > -1 ? radAccionAplicarNoConformidad.SelectedValue : "";
                    _accion.TipoDeMejora = chkMejora.SelectedIndex >= 0 ? chkMejora.SelectedValue : "";
                    _accion.TipoDeProyectoDeMejora = chkMejora.SelectedIndex == 1 ? drpTiposDeProyectosDeMejora.SelectedItem.Text : "";
                    _accion.Recursos = txtRecursos.Text;
                    _accion.PartesInteresadas = txtPartesInteresadas.Text;
                }
                else
                {
                    string _accionAplicar = "";
                    foreach (ListItem _item in chkPNC.Items)
                    {
                        if (_item.Selected)
                            _accionAplicar += _item.Value + "|";
                    }
                    _accion = new sgcAccion
                    {
                        IdEstadoAccion = 1,
                        CodigoAccion = _codigoAccion,
                        NumeroReporte = "C" + "-" + _codigoTipoDeAccion + "-" + _abreviadoDeProceso + DateTime.Now.ToString("yy") + "-" + string.Format("{0:000}", _correlativo),
                        IdProceso = int.Parse(drpProceso.SelectedValue),
                        PersonaQueDetecta = txtPersonaQueDetecta.Text,
                        Fecha = DateTime.Parse(txtFecha.Text),
                        IdViaDeteccion = int.Parse(drpViaDeteccion.SelectedValue),
                        IdAreaQueImpacta = int.Parse(drpAreaImpacto.SelectedValue),
                        IdTipoAccion = int.Parse(drpTipoAccion.SelectedValue),
                        Referencia = txtReferenciaHallazgo.Text,
                        DescripcionDelHallazgo = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? txtDescripcion.Text : "",
                        //AdjuntoDelHallazgo = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? (fupDescripcionHallazgo.HasFile ? _codigoAccion + fupDescripcionHallazgo.FileName.Substring(fupDescripcionHallazgo.FileName.LastIndexOf('.')) : "") : "",
                        AnalisisDeCausa = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? txtAnalisisDeCausa.Text : "",
                        //AdjuntoDelAnalisis = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? (fupAnalisisAdjunto.HasFile ? _codigoAccion + fupAnalisisAdjunto.FileName.Substring(fupAnalisisAdjunto.FileName.LastIndexOf('.')) : "") : "",
                        //AccionAplicar = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? (radAccionAplicarNoConformidad.SelectedIndex >= 0 ? radAccionAplicarNoConformidad.SelectedItem.Text : "") : "",
                        AccionAplicar = drpTipoAccion.SelectedItem.Text != "Mejora continua" ? _accionAplicar : "",
                        ValorAgregado = txtValorAgregado.Text,
                        DocumentosQueAfecta = txtDocumentosQueAfecta.Text,
                        Correlativo = _correlativo,
                        EstadoActual = drpTipoAccion.SelectedItem.Text == "Mejora continua" ? txtEstadoActual.Text : "",
                        EstadoEsperado = drpTipoAccion.SelectedItem.Text == "Mejora continua" ? txtEstadoEsperado.Text : "",
                        IdTipoProductoNoConforme = drpTipoAccion.SelectedItem.Text == "PNC" ? int.Parse(radTipoProductoNoConforme.SelectedValue) : (int?)null,
                        TipoDeMejora = chkMejora.SelectedIndex >= 0 ? chkMejora.SelectedValue : "",
                        TipoDeProyectoDeMejora = chkMejora.SelectedIndex == 1 ? drpTiposDeProyectosDeMejora.SelectedItem.Text : "",
                        Recursos = txtRecursos.Text,
                        PartesInteresadas = txtPartesInteresadas.Text
                };
                    _accion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);
                }

                if (_accion.Id <= 0 && MetodosAccion.Insertar(_accion, conZupla))
                {
                    _accion = MetodosAccion.BuscarPorCodigo(_accion.CodigoAccion, conZupla);
                    //// upload del adjuntos
                    if (drpTipoAccion.SelectedItem.Text == "Acción correctiva" || drpTipoAccion.SelectedItem.Text == "Acción preventiva")
                    {
                        foreach (GridViewRow _adjunto in grvAdjuntosDelHallazgo.Rows)
                        {
                            if (((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" || ((FileUpload)_adjunto.Cells[0].Controls[1]).HasFile)
                            {
                                sgcAccionAdjunto _accionAdjunto = new sgcAccionAdjunto
                                {
                                    CodigoDelAdjunto = DateTime.Now.ToString("yyyyMMddHHmmssff") + (((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf('.')) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.Substring(((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.LastIndexOf('.'))),
                                    Descripcion = ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf("\\") + 1).Substring(0, ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf("\\")).LastIndexOf('.') - 1) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.Substring(((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.LastIndexOf('.')),
                                    HallazgoAnalisis = false,
                                    IdAccion = _accion.Id,
                                    Adjunto = ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf("\\") + 1) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName
                                };

                                if (MetodosAccionAdjunto.Insertar(_accionAdjunto, conZupla))
                                {
                                    if (((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "")
                                    {
                                        System.IO.File.Copy(((LinkButton)_adjunto.Cells[0].Controls[3]).Text, Server.MapPath("~/SGC/Acciones/Adjuntos/") + _accionAdjunto.CodigoDelAdjunto);
                                    }
                                    else
                                    {
                                        ((FileUpload)_adjunto.Cells[0].Controls[1]).SaveAs(
                                            Server.MapPath("~/SGC/Acciones/Adjuntos/") +
                                            _accionAdjunto.CodigoDelAdjunto);
                                    }
                                    ((Label)_adjunto.Cells[0].Controls[5]).Text = "Archivo cargado con éxito.";
                                    ((Label)_adjunto.Cells[0].Controls[5]).BackColor = Color.Green;
                                }
                            }
                        }
                        foreach (GridViewRow _adjunto in grvAdjuntosDelAnalisis.Rows)
                        {
                            if (((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" || ((FileUpload)_adjunto.Cells[0].Controls[1]).HasFile)
                            {
                                sgcAccionAdjunto _accionAdjunto = new sgcAccionAdjunto
                                {
                                    CodigoDelAdjunto = DateTime.Now.ToString("yyyyMMddHHmmssff") + (((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf('.')) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.Substring(((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.LastIndexOf('.'))),
                                    Descripcion = ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf("\\") + 1).Substring(0, ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf("\\")).LastIndexOf('.') - 1) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.Substring(((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.LastIndexOf('.')),
                                    HallazgoAnalisis = true,
                                    IdAccion = _accion.Id,
                                    Adjunto = ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf("\\") + 1) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName
                                };

                                if (MetodosAccionAdjunto.Insertar(_accionAdjunto, conZupla))
                                {
                                    if (((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "")
                                    {
                                        System.IO.File.Copy(((LinkButton)_adjunto.Cells[0].Controls[3]).Text, Server.MapPath("~/SGC/Acciones/Adjuntos/") + _accionAdjunto.CodigoDelAdjunto);
                                    }
                                    else
                                    {
                                        ((FileUpload)_adjunto.Cells[0].Controls[1]).SaveAs(
                                            Server.MapPath("~/SGC/Acciones/Adjuntos/") +
                                            _accionAdjunto.CodigoDelAdjunto);
                                    }
                                    ((Label)_adjunto.Cells[0].Controls[5]).Text = "Archivo cargado con éxito.";
                                    ((Label)_adjunto.Cells[0].Controls[5]).BackColor = Color.Green;
                                }
                            }
                        }
                    }
                    else if (drpTipoAccion.SelectedItem.Text == "Mejora continua")
                    {
                        foreach (GridViewRow _adjunto in grvAdjuntosDelEstadoEsperado.Rows)
                        {
                            if (((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" || ((FileUpload)_adjunto.Cells[0].Controls[1]).HasFile)
                            {
                                sgcAccionAdjunto _accionAdjunto = new sgcAccionAdjunto
                                {
                                    CodigoDelAdjunto = DateTime.Now.ToString("yyyyMMddHHmmssff") + (((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf('.')) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.Substring(((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.LastIndexOf('.'))),
                                    Descripcion = ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf("\\") + 1).Substring(0, ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf("\\")).LastIndexOf('.') - 1) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.Substring(((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.LastIndexOf('.')),
                                    HallazgoAnalisis = false,
                                    IdAccion = _accion.Id,
                                    Adjunto = ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf("\\") + 1) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName
                                };

                                if (MetodosAccionAdjunto.Insertar(_accionAdjunto, conZupla))
                                {
                                    if (((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "")
                                    {
                                        System.IO.File.Copy(((LinkButton)_adjunto.Cells[0].Controls[3]).Text, Server.MapPath("~/SGC/Acciones/Adjuntos/") + _accionAdjunto.CodigoDelAdjunto);
                                    }
                                    else
                                    {
                                        ((FileUpload)_adjunto.Cells[0].Controls[1]).SaveAs(
                                            Server.MapPath("~/SGC/Acciones/Adjuntos/") +
                                            _accionAdjunto.CodigoDelAdjunto);
                                    }
                                    ((Label)_adjunto.Cells[0].Controls[5]).Text = "Archivo cargado con éxito.";
                                    ((Label)_adjunto.Cells[0].Controls[5]).BackColor = Color.Green;
                                }
                            }
                        }
                    }

                    int _idAccion = MetodosAccion.BuscarPorNumeroReporte(_accion.NumeroReporte, conZupla).Id;
                    foreach (GridViewRow _linea in grvPlanDeAccion.Rows)
                    {
                        sgcPlanAccion _planAccion = new sgcPlanAccion
                        {
                            IdAccion = _idAccion,
                            NumeroAccion = int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).Text),
                            Accion = ((TextBox)_linea.Cells[1].Controls[1]).Text,
                            Responsable = ((TextBox)_linea.Cells[2].Controls[1]).Text,
                            FechaInicio = DateTime.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text),
                            FechaFin = ((TextBox)_linea.Cells[4].Controls[1]).Text != "" ? DateTime.Parse(((TextBox)_linea.Cells[4].Controls[1]).Text) : (DateTime?)null,
                            Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                        };

                        MetodosPlanAccion.Insertar(_planAccion, conZupla);
                    }

                    lblError.Text = "Registro ingresado con éxito.";
                    lblError.ForeColor = System.Drawing.Color.Green;

                    lblCodigo.Text = _accion.NumeroReporte;
                    btnGuardar.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                //// Crear metodo para enviar correo de error
                lblError.Text = "En este momento no se puede procesar su solicitud, notifique el error al Analista de Sistemas e intente mas tarde.";

                lblError.ForeColor = System.Drawing.Color.Red;
            }

            sgcAccion _accionCreada = MetodosAccion.BuscarPorCodigo(_codigoAccion, conZupla);
            if (_accionCreada != null)
            {
                lblCodigo.Text = _accionCreada.NumeroReporte;

            }
        }
        else
        {
            lblError.Text = "Verifique el formulario y complete la información necesaria.";
            lblError.ForeColor = System.Drawing.Color.Red;
        }
    }

    private bool EsValidoElFormulario()
    {
        if(drpProceso.SelectedIndex > 0 &&
            txtPersonaQueDetecta.Text != "" &&
            txtFecha.Text != "" &&
            drpViaDeteccion.SelectedIndex > 0 &&
            drpAreaImpacto.SelectedIndex > 0)
        {
            if (drpTipoAccion.SelectedItem.Text == "PNC" && txtDescripcion.Text != "" && radTipoProductoNoConforme.SelectedIndex > -1)
                return true;
            if (drpTipoAccion.SelectedItem.Text != "Mejora continua" && drpTipoAccion.SelectedItem.Text != "PNC" && txtDescripcion.Text != "")
                return true;
            else if(drpTipoAccion.SelectedItem.Text == "Mejora continua" && txtEstadoActual.Text != "")
                return true;
            else
                return false;
        }
        else
            return false;
    }

    protected void drpTipoAccion_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTipoAccion.SelectedItem.Text == "Mejora continua")
        {
            trDatosPreventivaCorrectiva.Visible = false;
            trDatosMejora.Visible = true;
            tblDocumentosQueAfecta.Visible = true;
            trTipoProductoNoConforme.Visible = false;
        }
        else if (drpTipoAccion.SelectedItem.Text == "PNC")
        {
            trDatosPreventivaCorrectiva.Visible = true;
            trDatosMejora.Visible = false;
            tblDocumentosQueAfecta.Visible = false;
            //trValorAgregado.Visible = false;
            trTipoProductoNoConforme.Visible = true;
        }
        else if (drpTipoAccion.SelectedIndex > 0)
        {
            trDatosPreventivaCorrectiva.Visible = true;
            trDatosMejora.Visible = false;
            tblDocumentosQueAfecta.Visible = true;
            trValorAgregado.Visible = true;
            trTipoProductoNoConforme.Visible = false;
        }
    }

    protected void lnkDescargarAdjuntoDelHallazgo_Click(object sender, EventArgs e)
    {

    }

    protected void lnkDescargarAdjuntoDelAnalisis_Click(object sender, EventArgs e)
    {

    }

    protected void lnkDescargarAdjuntoDelEstadoEsperado_Click(object sender, EventArgs e)
    {

    }

    protected void grvAdjuntosDelAnalisis_RowDataBound(object sender, GridViewRowEventArgs e)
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

    protected void grvAdjuntosDelHallazgo_RowDataBound(object sender, GridViewRowEventArgs e)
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

    protected void btnAgregarAdjuntoDelEstadoEsperado_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow _adjunto in grvAdjuntosDelEstadoEsperado.Rows)
        {
            dtAdjuntosDelEstadoEsperado.Rows.Add(
                null,
                ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(0, ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf('.')) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.Substring(0, ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.LastIndexOf('.')),
                DateTime.Now.ToString("yyyyMMddHHmmssff") + (((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(0, ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf('.')) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.Substring(((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.LastIndexOf('.'))),
                ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf("\\")) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName,
                ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text : ((FileUpload)_adjunto.Cells[0].Controls[1]).PostedFile.FileName
                );
        }
        dtAdjuntosDelEstadoEsperado.Rows.Add(null, null);
        grvAdjuntosDelEstadoEsperado.DataSource = dtAdjuntosDelEstadoEsperado;
        grvAdjuntosDelEstadoEsperado.DataBind();
    }

    protected void btnAgregarAdjuntoDelAnalisis_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow _adjunto in grvAdjuntosDelAnalisis.Rows)
        {
            dtAdjuntosDelAnalisis.Rows.Add(
                null,
                ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(0, ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf('.')) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.Substring(0, ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.LastIndexOf('.')),
                DateTime.Now.ToString("yyyyMMddHHmmssff") + (((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(0, ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf('.')) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.Substring(((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.LastIndexOf('.'))),
                ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf("\\")) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName,
                ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text : ((FileUpload)_adjunto.Cells[0].Controls[1]).PostedFile.FileName
                );
        }
        dtAdjuntosDelAnalisis.Rows.Add(null, null);
        grvAdjuntosDelAnalisis.DataSource = dtAdjuntosDelAnalisis;
        grvAdjuntosDelAnalisis.DataBind();
    }

    protected void btnAgregarAdjuntoDelHallazgo_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow _adjunto in grvAdjuntosDelHallazgo.Rows)
        {
            dtAdjuntosDelHallazgo.Rows.Add(
                null,
                ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(0, ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf('.')) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.Substring(0, ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.LastIndexOf('.')),
                DateTime.Now.ToString("yyyyMMddHHmmssff") + (((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(0, ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf('.')) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.Substring(((FileUpload)_adjunto.Cells[0].Controls[1]).FileName.LastIndexOf('.'))),
                ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text.Substring(((LinkButton)_adjunto.Cells[0].Controls[3]).Text.LastIndexOf("\\")) : ((FileUpload)_adjunto.Cells[0].Controls[1]).FileName,
                ((LinkButton)_adjunto.Cells[0].Controls[3]).Text != "" ? ((LinkButton)_adjunto.Cells[0].Controls[3]).Text : ((FileUpload)_adjunto.Cells[0].Controls[1]).PostedFile.FileName
                );
        }
        dtAdjuntosDelHallazgo.Rows.Add(null, null);
        grvAdjuntosDelHallazgo.DataSource = dtAdjuntosDelHallazgo;
        grvAdjuntosDelHallazgo.DataBind();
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