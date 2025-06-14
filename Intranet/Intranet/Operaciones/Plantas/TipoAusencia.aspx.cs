using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Operaciones_TipoAusencias_TipoAusencia : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de tipos de ausencia" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProTipoAusencia.Substring(0, 1) == "1")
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

        List<proTipoAusencia> _tipoAusencias = MetodosTipoAusencia.ObtenerTodos(conZupla);
        grvTipoAusencias.DataSource = _tipoAusencias;
        grvTipoAusencias.DataBind();

        if (!Page.IsPostBack)
        {

        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        proTipoAusencia _tipoAusencia = MetodosTipoAusencia.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigoTipoAusencia.Text = _tipoAusencia.CodigoTipoAusencia;
        txtDescripcion.Text = _tipoAusencia.Descripcion;

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvTipoAusencias.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvTipoAusencias.SelectedIndex = fila.RowIndex;
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProTipoAusencia.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoTipoAusencia.Text != "")
        {
            try
            {
                proTipoAusencia _tipoAusencia = new proTipoAusencia
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoTipoAusencia = txtCodigoTipoAusencia.Text,
                    Descripcion = txtDescripcion.Text,
                };
                if (_tipoAusencia.Id == 0)
                {
                    if (MetodosTipoAusencia.Insertar(_tipoAusencia, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosTipoAusencia.Actualizar(_tipoAusencia, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<proTipoAusencia> _tipoAusencias = MetodosTipoAusencia.ObtenerTodos(conZupla);
                grvTipoAusencias.DataSource = _tipoAusencias;
                grvTipoAusencias.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProTipoAusencia.Substring(2, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (lblId.Text == "")
        {
            lblError.Text = "Seleccione un registro para eliminar.";
            lblError.ForeColor = System.Drawing.Color.Red;
        }
        else
        {
            try
            {
                if (MetodosAusencia.BuscarPorTipoAusencia(int.Parse(lblId.Text), conZupla) == null)
                {
                    if (MetodosTipoAusencia.Borrar(int.Parse(lblId.Text), conZupla))
                    {
                        lblError.Text = "Registro eliminado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }

                    List<proTipoAusencia> _tipoAusencias = MetodosTipoAusencia.ObtenerTodos(conZupla);
                    grvTipoAusencias.DataSource = _tipoAusencias;
                    grvTipoAusencias.DataBind();
                }
                else
                {
                    lblError.Text = Recursos.ImposibleEliminar;
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    private void LimpiarFormulario()
    {
        lblId.Text = "";
        txtCodigoTipoAusencia.Text = "";
        txtDescripcion.Text = "";

        lblError.Text = "";
    }
}