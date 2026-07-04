using Datos;
using Datos.General;
using Datos.Produccion;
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

public partial class Operaciones_Plantas_Plantas : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de plantas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProPlanta.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\matencio" }.Contains(User.Identity.Name))
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else if (Environment.MachineName == "ELVISNAVA")
        {
            //Response.Redirect("~/Login.aspx");
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        List<proPlanta> _plantas = MetodosPlanta.ObtenerTodos(conZupla);
        grvPlantas.DataSource = _plantas;
        grvPlantas.DataBind();

        if (!Page.IsPostBack)
        {

        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        proPlanta _planta = MetodosPlanta.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtNombre.Text = _planta.Nombre;
        txtDescripcion.Text = _planta.Descripcion;

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvPlantas.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvPlantas.SelectedIndex = fila.RowIndex;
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
        if (_usuario != null && _usuario.ProPlanta.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtNombre.Text != "")
        {
            try
            {
                proPlanta _planta = new proPlanta
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    Nombre = txtNombre.Text,
                    Descripcion = txtDescripcion.Text,
                };
                if (_planta.Id == 0)
                {
                    if (MetodosPlanta.Insertar(_planta, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosPlanta.Actualizar(_planta, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<proPlanta> _plantas = MetodosPlanta.ObtenerTodos(conZupla);
                grvPlantas.DataSource = _plantas;
                grvPlantas.DataBind();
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
        if (_usuario != null && _usuario.ProPlanta.Substring(2, 1) != "1")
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
                if (MetodosProduccion.BuscarPorPlanta(Int32.Parse(lblId.Text), conZupla) == null)
                {
                    if (MetodosPlanta.Borrar(Int32.Parse(lblId.Text), conZupla))
                    {
                        lblError.Text = "Registro eliminado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }

                    List<proPlanta> _plantas = MetodosPlanta.ObtenerTodos(conZupla);
                    grvPlantas.DataSource = _plantas;
                    grvPlantas.DataBind();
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
        txtNombre.Text = "";
        txtDescripcion.Text = "";

        lblError.Text = "";
    }
}