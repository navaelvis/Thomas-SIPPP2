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

public partial class SGC_Acciones_AvanceAccion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dtAdjuntosDelHallazgo = new DataTable();
    private DataTable dtAdjuntosDelAnalisis = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registro de avance de acciones" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SgcAvanceAccion.Substring(0, 1) == "1")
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
        if (!IsPostBack)
        {
            List<sgcUsuarioProceso> _usuarioProcesos = MetodosUsuarioProceso.BuscarPorUserName(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            List<sgcProceso> _procesos = MetodosProceso.ObtenerTodos(conZupla);//.Where(pro => _usuarioProcesos.Select(usuPro => usuPro.IdProceso).Contains(pro.Id)).ToList();
            foreach (sgcProceso _proceso in _procesos)
            {
                drpProcesos.Items.Add(new ListItem(_proceso.CodigoProceso, _proceso.Id.ToString()));
            }
            drpProcesos.Items.Insert(0, "Todos");

            List<sgcTipoAccion> _tipos = MetodosTipoAccion.ObtenerTodos(conZupla).Where(tip => tip.Calidad && tip.Activo).ToList();
            foreach (sgcTipoAccion _tipo in _tipos)
            {
                drpTiposAcciones.Items.Add(new ListItem(_tipo.CodigoTipoAccion, _tipo.Id.ToString()));
            }
            drpTiposAcciones.Items.Insert(0, "Todos");

            List<sgcEstadoAccion> _estados = MetodosEstadoAccion.ObtenerTodos(conZupla).Where(est => est.Calidad).ToList();
            foreach (sgcEstadoAccion _estado in _estados)
            {
                drpEstadosAccion.Items.Add(new ListItem(_estado.CodigoEstadoAccion, _estado.Id.ToString()));
            }
            drpEstadosAccion.Items.Insert(0, "Todos");

            List<sgcViaDeteccion> _vaDeteccions = MetodosViaDeteccion.ObtenerTodos(conZupla).Where(via => via.Calidad).ToList();
            foreach (sgcViaDeteccion _vaDeteccion in _vaDeteccions)
            {
                drpViasDeteccion.Items.Add(new ListItem(_vaDeteccion.CodigoViaDeteccion, _vaDeteccion.Id.ToString()));
            }
            drpViasDeteccion.Items.Insert(0, "Todos");

            EnlazarAccionesAlGrid(MetodosAccion.BuscarAccionesAbiertas(conZupla), _procesos, _estados, _vaDeteccions);

            tcTipoDeMejora.Visible = tcDrpTipoDeMejora.Visible = false;
            tcCheckBoxesPermisoDeDeviacion.Visible = tcFiltroDePermisoDeDesviacion.Visible = false;
        }
        lblInfo.Text = "";
    }

    private void EnlazarAccionesAlGrid(List<sgcAccion> pAcciones, List<sgcProceso> pProcesos, List<sgcEstadoAccion> pEstados, List<sgcViaDeteccion> pViaDeteccions)
    {
        if(drpTiposAcciones.SelectedItem.Text == "Mejora continua")
        {
            if (drpTipoDeMejora.SelectedItem.Text == "Mejora")
                pAcciones = pAcciones.Where(acc => acc.NumeroReporte.Contains("-M-")).ToList();
            if (drpTipoDeMejora.SelectedItem.Text == "Proyecto de mejora")
                pAcciones = pAcciones.Where(acc => acc.NumeroReporte.Contains("-PM-")).ToList();
        }

        DataTable dtAcciones = new DataTable();
        dtAcciones.Columns.Add("id");
        dtAcciones.Columns.Add("codigoAccion");
        dtAcciones.Columns.Add("proceso");
        dtAcciones.Columns.Add("fecha");
        dtAcciones.Columns.Add("ViaDeteccion");
        dtAcciones.Columns.Add("estado");
        dtAcciones.Columns.Add("descripcion");
        dtAcciones.Columns.Add("exetnsionDeFechaFin");
        foreach (sgcAccion _accion in pAcciones
            .OrderByDescending(acc => acc.Id)
            .Where(acc => pProcesos.Select(pro => pro.Id).Contains(acc.IdProceso)))
        {
            dtAcciones.Rows.Add(
                _accion.Id,
                _accion.NumeroReporte,
                pProcesos.Where(pro => pro.Id == _accion.IdProceso).First().CodigoProceso,
                _accion.Fecha.ToShortDateString(),
                pViaDeteccions.Where(via => via.Id == _accion.IdViaDeteccion).First().CodigoViaDeteccion,
                pEstados.Where(est => est.Id == _accion.IdEstadoAccion).First().CodigoEstadoAccion,
                //_accion.IdTipoAccion == 1 || _accion.IdTipoAccion == 2 ? _accion.DescripcionDelHallazgo : (_accion.IdTipoAccion == 3 ? _accion.EstadoActual : "")
                _accion.IdTipoAccion == 1 || _accion.IdTipoAccion == 2 || _accion.IdTipoAccion == 4 ?
                (_accion.DescripcionDelHallazgo.Length > 100 ? _accion.DescripcionDelHallazgo.Substring(0, 90) + "..." : _accion.DescripcionDelHallazgo) :
                (_accion.IdTipoAccion == 3 ? (_accion.EstadoActual.Length > 100 ? _accion.EstadoActual.Substring(0, 90) + "..." : _accion.EstadoActual) :
                "")
                );
        }

        grvAcciones.DataSource = dtAcciones;
        grvAcciones.DataBind();

        lblTotalAcciones.Text = grvAcciones.Rows.Count.ToString();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.SgcAvanceAccion.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        int _idProceso = MetodosAccion.Buscar(int.Parse(((LinkButton)grvAcciones.Rows[grvAcciones.SelectedIndex].Cells[0].Controls[1]).ToolTip), conZupla).IdProceso;
        List<sgcUsuarioProceso> _usuarioProcesos = MetodosUsuarioProceso.BuscarPorUserName(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        List<sgcProceso> _procesos = MetodosProceso.ObtenerTodos(conZupla).Where(pro => _usuarioProcesos.Select(usuPro => usuPro.IdProceso).Contains(pro.Id)).ToList();
        if (_procesos.Any(pro => pro.Id == _idProceso))
        {
            try
            {
                MetodosSeguimientoAccion.BorrarPorIdAccion(int.Parse(grvAvance.ToolTip), conZupla);

                foreach (GridViewRow _linea in grvAvance.Rows)
                {

                    sgcSeguimientoAccion _avance = new sgcSeguimientoAccion
                    {
                        IdAccion = int.Parse(((LinkButton)grvAcciones.Rows[grvAcciones.SelectedIndex].Cells[0].Controls[1]).ToolTip),
                        Fecha = DateTime.Parse(((TextBox)_linea.Cells[0].Controls[1]).Text),
                        Comentario = ((TextBox)_linea.Cells[1].Controls[1]).Text,
                        PorcentajeDeAvance = int.Parse(((TextBox)_linea.Cells[2].Controls[1]).Text),
                        ExtensionDeFechaFin = ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? DateTime.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text) : (DateTime?)null
                    };
                    MetodosSeguimientoAccion.Insertar(_avance, conZupla);
                }

                sgcAccion _accion = MetodosAccion.Buscar(int.Parse(((LinkButton)grvAcciones.Rows[grvAcciones.SelectedIndex].Cells[0].Controls[1]).ToolTip), conZupla);
                _accion.IdEstadoAccion = 1;
                MetodosAccion.Actualizar(_accion, conZupla);

                lblError.Text = "Registro ingresado con éxito.";
                lblError.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }
        else
        {
            lblError.Text = "Verifique el formulario y complete la información necesaria. Puede que no tenga permisos sobre este proceso.";
            lblError.ForeColor = System.Drawing.Color.Red;
        }
    }

    protected void btnCodigo_Click(object sender, EventArgs e)
    {
        GridViewRow _linea = (GridViewRow)((Control)((Control)sender).Parent).Parent;
        _linea.Focus();
        for (int i = 0; i < grvAcciones.Rows.Count; i++)
        {
            if (grvAcciones.Rows[i] == _linea)
            {
                grvAcciones.SelectedIndex = i;
                break;
            }
        }

        List<sgcSeguimientoAccion> _avances = MetodosSeguimientoAccion.BuscarPorIdAccion(int.Parse(((LinkButton)sender).ToolTip), conZupla);
        grvAvance.DataSource = _avances;
        grvAvance.DataBind();
        grvAvance.ToolTip = ((LinkButton)sender).ToolTip;

        MostrarAccionEnPanelVerAccion(int.Parse(((LinkButton)sender).ToolTip));
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        
        List<sgcProceso> _procesos = MetodosProceso.ObtenerTodos(conZupla);
        List<sgcEstadoAccion> _estados = MetodosEstadoAccion.ObtenerTodos(conZupla);
        List<sgcViaDeteccion> _vaDeteccions = MetodosViaDeteccion.ObtenerTodos(conZupla);
        List<sgcUsuarioProceso> _usuarioProcesos = MetodosUsuarioProceso.BuscarPorUserName(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

        List<string> _filtroAccionAAplicar = new List<string>();
        if (chkPermisoDeDesviacion.Checked)
            _filtroAccionAAplicar.Add("Permiso de desviación");

        if (drpProcesos.SelectedIndex > 0)
        {
            EnlazarAccionesAlGrid(ServicioSgcAccion.FiltrarAcciones(
                int.Parse(drpProcesos.SelectedValue),
                drpTiposAcciones.SelectedIndex > 0 ? int.Parse(drpTiposAcciones.SelectedValue) : 0,
                drpEstadosAccion.SelectedIndex > 0 ? int.Parse(drpEstadosAccion.SelectedValue) : 0,
                drpViasDeteccion.SelectedIndex > 0 ? int.Parse(drpViasDeteccion.SelectedValue) : 0,
                _filtroAccionAAplicar
                ),
                _procesos, _estados, _vaDeteccions);
        }
        else
        {
            EnlazarAccionesAlGrid(ServicioSgcAccion.FiltrarAcciones(
                _procesos.Select(x => x.Id).ToList(),
                drpTiposAcciones.SelectedIndex > 0 ? int.Parse(drpTiposAcciones.SelectedValue) : 0,
                drpEstadosAccion.SelectedIndex > 0 ? int.Parse(drpEstadosAccion.SelectedValue) : 0,
                drpViasDeteccion.SelectedIndex > 0 ? int.Parse(drpViasDeteccion.SelectedValue) : 0,
                _filtroAccionAAplicar
                ),
                _procesos, _estados, _vaDeteccions);
        }
    }

    protected void btnAvanceAccion_Click(object sender, EventArgs e)
    {
        if (grvAcciones.SelectedIndex < 0)
            return;

        DataTable dtAvances = new DataTable();
        dtAvances.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("fecha"),
            new DataColumn("comentario"),
            new DataColumn("porcentajeDeAvance"),
            new DataColumn("extensionDeFechaFin")
        });
        foreach (GridViewRow _linea in grvAvance.Rows)
        {
            dtAvances.Rows.Add(
                ((TextBox)_linea.Cells[0].Controls[1]).ToolTip,
                ((TextBox)_linea.Cells[0].Controls[1]).Text,
                ((TextBox)_linea.Cells[1].Controls[1]).Text,
                ((TextBox)_linea.Cells[2].Controls[1]).Text,
                ((TextBox)_linea.Cells[3].Controls[1]).Text);
        }
        dtAvances.Rows.Add(null, DateTime.Now.ToShortDateString(), null, null);
        grvAvance.DataSource = dtAvances;
        grvAvance.DataBind();
    }

    protected void btnCerrarAccion_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.SgcCerrarAccion.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (grvAcciones.SelectedIndex < 0)
        {
            lblInfo.Text = "No se ha seleccionado alguna acción todavia.";
            lblInfo.ForeColor = Color.Red;
        }
        else
        {
            string _numeroDeReporte = ((LinkButton)grvAcciones.Rows[grvAcciones.SelectedIndex].Cells[0].Controls[1]).Text;

            if (ServicioSgcAccion.CerrarAccionPorNumeroDeReporte(_numeroDeReporte, User.Identity.Name.Split('\\').ElementAt(1)))
            {
                lblInfo.Text = "La acción " + _numeroDeReporte + " ha sido marcada como cerrada.";
                lblInfo.ForeColor = Color.Green;
            }
            else
            {
                lblInfo.Text = "No se ha cerrado la acción, comunique el problema a la coordinación Gestión de Calidad y SHA.";
                lblInfo.ForeColor = Color.Red;
            }
        }
    }

    protected void btnPausarAccion_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.SgcCerrarAccion.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (grvAcciones.SelectedIndex < 0)
        {
            lblInfo.Text = "No se ha seleccionado alguna acción todavia.";
            lblInfo.ForeColor = Color.Red;
        }
        else
        {
            string _numeroDeReporte = ((LinkButton)grvAcciones.Rows[grvAcciones.SelectedIndex].Cells[0].Controls[1]).Text;

            try
            {
                if (ServicioSgcAccion.PausarAccionPorNumeroDeReporte(_numeroDeReporte, User.Identity.Name.Split('\\').ElementAt(1)))
                {
                    lblInfo.Text = "La acción " + _numeroDeReporte + " ha sido marcada como pausada.";
                    lblInfo.ForeColor = Color.Green;
                }
                else
                {
                    lblInfo.Text = "No se ha pausado la acción, comunique el problema a la coordinación Gestión de Calidad y SHA.";
                    lblInfo.ForeColor = Color.Red;
                }
            }
            catch
            {
                lblInfo.Text = "No se ha pausado la acción, comunique el problema a la coordinación Gestión de Calidad y SHA.";
                lblInfo.ForeColor = Color.Red;
            }
        }
    }

    private void LimpiarPanelVerAccion()
    {
        grvPlanDeAccion.DataSource = null;
        grvPlanDeAccion.DataBind();

        txtDescripcion.Text = "";

        grvAdjuntosDelHallazgo.DataSource = null;
        grvAdjuntosDelHallazgo.DataBind();

        txtAnalisisDeCausa.Text = "";
        dtAdjuntosDelAnalisis.Rows.Add(null, null);
        grvAdjuntosDelAnalisis.DataSource = null;
        grvAdjuntosDelAnalisis.DataBind();
        txtValorAgregado.Text = "";
        radAccionAplicarNoConformidad.SelectedIndex = -1;
        txtEstadoActual.Text = "";
        txtEstadoEsperado.Text = "";
        txtDocumentosQueAfecta.Text = "";
        tblDocumentosQueAfecta.Visible = false;

        trDatosPreventivaCorrectiva.Visible = false;
        trDatosMejora.Visible = false;

        grvPlanDeAccion.DataSource = null;
        grvPlanDeAccion.DataBind();
        pnlVerAccion.Visible = false;
    }

    private void MostrarAccionEnPanelVerAccion(int pIdAccion)
    {
        LimpiarPanelVerAccion();

        sgcAccion _accion = MetodosAccion.Buscar(pIdAccion, conZupla);

        if (_accion != null && _accion.IdEstadoAccion != 2)
        {
            List<sgcAccionAdjunto> _adjuntosPorAccion = MetodosAccionAdjunto.BuscarPorIdAccion(_accion.Id, conZupla);
            //txtCriterioDeBusqueda.Text = "";
            //txtCriterioDeBusqueda.Visible = false;
            //btnBuscarAccion.Visible = false;

            //btnNumeroReporte.Text = _accion.NumeroReporte;
            //btnNumeroReporte.Visible = true;

            //lblId.Text = _accion.Id.ToString();
            //drpProceso.SelectedIndex = drpProceso.Items.IndexOf(drpProceso.Items.FindByValue(_accion.IdProceso.ToString()));
            //txtPersonaQueDetecta.Text = _accion.PersonaQueDetecta;
            //txtFecha.Text = _accion.Fecha.ToShortDateString();
            //drpTipoAccion.SelectedIndex = drpTipoAccion.Items.IndexOf(drpTipoAccion.Items.FindByValue(_accion.IdTipoAccion.ToString()));
            //drpViaDeteccion.SelectedIndex = drpViaDeteccion.Items.IndexOf(drpViaDeteccion.Items.FindByValue(_accion.IdViaDeteccion.ToString()));
            //drpAreaImpacto.SelectedIndex = drpAreaImpacto.Items.IndexOf(drpAreaImpacto.Items.FindByValue(_accion.IdAreaQueImpacta.ToString()));
            string[] _pnc = _accion.AccionAplicar.Split('|');
            foreach (ListItem _item in chkPNC.Items)
                _item.Selected = _pnc.Contains(_item.Value);
            radAccionAplicarNoConformidad.SelectedIndex = _accion.IdTipoAccion == 4 ?
                radAccionAplicarNoConformidad.Items.IndexOf(radAccionAplicarNoConformidad.Items.FindByValue(_accion.TipoDeCorreccion)) : -1;
            //trTipoProductoNoConforme.Visible = _accion.IdTipoAccion == 4;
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
            txtValorAgregado.Text = _accion.ValorAgregado;
            radAccionAplicarNoConformidad.SelectedIndex = _accion.IdTipoAccion == 4 ?
                radAccionAplicarNoConformidad.Items.IndexOf(radAccionAplicarNoConformidad.Items.FindByValue(_accion.AccionAplicar)) : -1;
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
            txtDocumentosQueAfecta.Text = _accion.DocumentosQueAfecta;
            tblDocumentosQueAfecta.Visible = _accion.IdTipoAccion != 4;

            //// adecua la interface si es preventiva/correctiva o mejora
            if (_accion.IdTipoAccion != 3)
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
            if (_planAccion.Count > 0)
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
            pnlVerAccion.Visible = true;
        }
    }

    protected void drpTiposAcciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        chkPermisoDeDesviacion.Checked = false;

        if (drpTiposAcciones.SelectedItem.Text == "Mejora continua")
        {
            tcCheckBoxesPermisoDeDeviacion.Visible = tcFiltroDePermisoDeDesviacion.Visible = false;
            tcTipoDeMejora.Visible = tcDrpTipoDeMejora.Visible = true;
        }
        else if (drpTiposAcciones.SelectedItem.Text == "Acción correctiva" || drpTiposAcciones.SelectedItem.Text == "PNC")
        {
            tcCheckBoxesPermisoDeDeviacion.Visible = tcFiltroDePermisoDeDesviacion.Visible = true;
            tcTipoDeMejora.Visible = tcDrpTipoDeMejora.Visible = false;
        }
        else
        {
            tcCheckBoxesPermisoDeDeviacion.Visible = tcFiltroDePermisoDeDesviacion.Visible = false;
            tcTipoDeMejora.Visible = tcDrpTipoDeMejora.Visible = false;
        }

    }
}