using Datos;
using Datos.General;
using Datos.SGC;
using Datos.SHA;
using Dominio.General;
using Dominio.SGC;
using Dominio.SHA;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SHA_Acciones_CrearAccionSHA : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    //private DataTable dtAdjuntosDelHallazgo = new DataTable();
    //private DataTable dtAdjuntosDelAnalisis = new DataTable();
    //private DataTable dtAdjuntosDelEstadoEsperado = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SHA";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Crear acción SHA" });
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
            List<shaAreaImpacto> _areasImpacto = Datos.SHA.MetodosAreaImpacto.ObtenerTodos(conZupla);
            foreach (shaAreaImpacto _area in _areasImpacto)
            {
                drpProceso.Items.Add(new ListItem(_area.CodigoAreaImpacto, _area.Id.ToString()));
            }
            drpProceso.Items.Insert(0, "Seleccione...");

            List<sgcViaDeteccion> _vaDeteccions = MetodosViaDeteccion.ObtenerTodos(conZupla).Where(via => via.Activa && via.SHA).ToList();
            foreach (sgcViaDeteccion _vaDeteccion in _vaDeteccions)
            {
                drpViaDeteccion.Items.Add(new ListItem(_vaDeteccion.CodigoViaDeteccion, _vaDeteccion.Id.ToString()));
            }
            drpViaDeteccion.Items.Insert(0, "Seleccione...");

            txtFecha.Text = DateTime.Now.ToShortDateString();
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
                int _correlativo = MetodosAccionSHA.SiguienteCorrelativo(DateTime.Parse(txtFecha.Text).Year, conZupla) + 1;
                string _abreviado = Datos.SHA.MetodosAreaImpacto.Buscar(int.Parse(drpProceso.SelectedValue), conZupla).Abreviado;
                
                shaAccionSHA _accion;

                if (lblCodigo.Text != "")
                {
                    _accion = MetodosAccionSHA.BuscarPorNumeroReporte(lblCodigo.Text, conZupla);
                    _accion.IdEstadoAccion = 1;
                    _accion.CodigoAccion = _codigoAccion;
                    _accion.NumeroReporte = "S" + "-" +
                        //(drpTipoAccion.SelectedIndex == 1 ? "AC" : (drpTipoAccion.SelectedIndex == 2 ? "AP" : (drpTipoAccion.SelectedIndex == 3 ? "M" : (drpTipoAccion.SelectedIndex == 4 ? "PNC" : "")))) + "-" +
                                    _abreviado + DateTime.Now.ToString("yy") + "-" +
                                    string.Format("{0:000}", _correlativo);
                    //_accion.IdProceso = int.Parse(drpAreaImpacto.SelectedValue);
                    _accion.PersonaQueDetecta = txtPersonaQueDetecta.Text;
                    _accion.Fecha = DateTime.Parse(txtFecha.Text);
                    _accion.IdViaDeteccion = int.Parse(drpViaDeteccion.SelectedValue);
                    _accion.IdProceso = int.Parse(drpProceso.SelectedValue);
                    _accion.Correlativo = _correlativo;
                    _accion.Referencia = txtReferencia.Text;
                    _accion.LugarEspecifico = txtLugarEspecifico.Text;
                    _accion.SituacionDetectada = txtSituacionDetectada.Text;
                }
                else
                {
                    _accion = new shaAccionSHA
                    {
                        IdEstadoAccion = 1,
                        CodigoAccion = _codigoAccion,
                        NumeroReporte = "S" + "-" +
                        //(drpTipoAccion.SelectedIndex == 1 ? "AC" : (drpTipoAccion.SelectedIndex == 2 ? "AP" : (drpTipoAccion.SelectedIndex == 3 ? "M" : (drpTipoAccion.SelectedIndex == 4 ? "PNC" : "")))) + "-" +
                                    _abreviado + DateTime.Now.ToString("yy") + "-" +
                                    string.Format("{0:000}", _correlativo),
                        //IdProceso = int.Parse(drpProceso.SelectedValue),
                        PersonaQueDetecta = txtPersonaQueDetecta.Text,
                        Fecha = DateTime.Parse(txtFecha.Text),
                        IdViaDeteccion = int.Parse(drpViaDeteccion.SelectedValue),
                        IdProceso = int.Parse(drpProceso.SelectedValue),
                        Correlativo = _correlativo,
                        Referencia = txtReferencia.Text,
                        LugarEspecifico = txtLugarEspecifico.Text,
                        SituacionDetectada = txtSituacionDetectada.Text
                    };
                    _accion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);
                }

                if (_accion.Id <= 0 && MetodosAccionSHA.Insertar(_accion, conZupla))
                {
                    _accion = MetodosAccionSHA.BuscarPorCodigo(_accion.CodigoAccion, conZupla);

                    int _idAccion = MetodosAccionSHA.BuscarPorNumeroReporte(_accion.NumeroReporte, conZupla).Id;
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
                }
            }
            catch (Exception ex)
            {
                //// Crear metodo para enviar correo de error
                lblError.Text = "En este momento no se puede procesar su solicitud, notifique el error al Analista de Sistemas e intente mas tarde." + "&nbsp;" + ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }

            shaAccionSHA _accionCreada = MetodosAccionSHA.BuscarPorCodigo(_codigoAccion, conZupla);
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
        if (drpProceso.SelectedIndex > 0 &&
            txtPersonaQueDetecta.Text != "" &&
            txtFecha.Text != "" &&
            drpViaDeteccion.SelectedIndex > 0)
            return true;
        else
            return false;
    }
}