using Datos;
using Datos.Compras;
using Datos.General;
using Dominio.Compras;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Requisicion_PrioridadRequisicionDeCompra : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de estados de acción" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComRequisicionDeCompra.Substring(0, 1) == "1")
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

        grvPrioridadRequisiscionDeCompras.DataSource = MetodosPrioridadRequisicionDeCompra.ObtenerTodos(conZupla);
        grvPrioridadRequisiscionDeCompras.DataBind();

        if (!Page.IsPostBack)
        {

        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        comPrioridadRequisicionDeCompra _prioridad = MetodosPrioridadRequisicionDeCompra.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigoPrioridadRequisiscionDeCompra.Text = _prioridad.CodigoDePrioridad;
        txtDescripcion.Text = _prioridad.Descripcion;

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvPrioridadRequisiscionDeCompras.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvPrioridadRequisiscionDeCompras.SelectedIndex = fila.RowIndex;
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
        if (_usuario != null && _usuario.ComRequisicionDeCompra.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoPrioridadRequisiscionDeCompra.Text != "")
        {
            try
            {
                comPrioridadRequisicionDeCompra _prioridad = new comPrioridadRequisicionDeCompra
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoDePrioridad = txtCodigoPrioridadRequisiscionDeCompra.Text,
                    Descripcion = txtDescripcion.Text,
                    Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                };
                if (_prioridad.Id == 0)
                {
                    if (MetodosPrioridadRequisicionDeCompra.Insertar(_prioridad, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosPrioridadRequisicionDeCompra.Actualizar(_prioridad, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<comPrioridadRequisicionDeCompra> _prioridades = MetodosPrioridadRequisicionDeCompra.ObtenerTodos(conZupla);
                grvPrioridadRequisiscionDeCompras.DataSource = _prioridades;
                grvPrioridadRequisiscionDeCompras.DataBind();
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
        txtCodigoPrioridadRequisiscionDeCompra.Text = "";
        txtDescripcion.Text = "";

        lblError.Text = "";
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {

    }
}