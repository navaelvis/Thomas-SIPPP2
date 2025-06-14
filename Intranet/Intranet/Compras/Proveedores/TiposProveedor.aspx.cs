using Datos.General;
using Datos.Compras;
using Dominio.General;
using Dominio.Compras;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;
using Transversal.App_GlobalResources;
using Datos;

public partial class Compras_Proveedores_TiposProveedor : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de tipos de proveedor" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComTipoProveedor.Substring(0, 1) == "1")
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

        List<comTipoProveedor> _tipoProveedors = MetodosTipoProveedor.ObtenerTodos(conZupla);
        grvTiposProveedor.DataSource = _tipoProveedors;
        grvTiposProveedor.DataBind();

        if (!Page.IsPostBack)
        {
            drpGrupoProveedor.DataSource = MetodosGrupoProveedor.ObtenerTodos(conZupla);
            drpGrupoProveedor.DataTextField = "codigoGrupoProveedor";
            drpGrupoProveedor.DataValueField = "id";
            drpGrupoProveedor.DataBind();
            drpGrupoProveedor.Items.Insert(0, "Seleccione...");
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        comTipoProveedor _tipoProveedor = MetodosTipoProveedor.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigoTipoProveedor.Text = _tipoProveedor.CodigoTipoProveedor;
        txtDescripcion.Text = _tipoProveedor.Descripcion;
        drpGrupoProveedor.SelectedIndex = _tipoProveedor.IdGrupoProveedor.HasValue ? drpGrupoProveedor.Items.IndexOf(drpGrupoProveedor.Items.FindByValue(_tipoProveedor.IdGrupoProveedor.ToString())) : 0;

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvTiposProveedor.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvTiposProveedor.SelectedIndex = fila.RowIndex;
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
        if (_usuario != null && _usuario.ComTipoProveedor.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoTipoProveedor.Text != "")
        {
            try
            {
                comTipoProveedor _tipoProveedor = new comTipoProveedor
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoTipoProveedor = txtCodigoTipoProveedor.Text,
                    Descripcion = txtDescripcion.Text,
                    IdGrupoProveedor = int.Parse(drpGrupoProveedor.SelectedValue)
                };
                if (_tipoProveedor.Id == 0)
                {
                    if (MetodosTipoProveedor.Insertar(_tipoProveedor, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosTipoProveedor.Actualizar(_tipoProveedor, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<comTipoProveedor> _tipoProveedors = MetodosTipoProveedor.ObtenerTodos(conZupla);
                grvTiposProveedor.DataSource = _tipoProveedors;
                grvTiposProveedor.DataBind();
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
        if (_usuario != null && _usuario.ComTipoProveedor.Substring(2, 1) != "1")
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
                if (MetodosProveedor.BuscarPorTipoProveedor(int.Parse(lblId.Text), conZupla) == null)
                {
                    if (MetodosTipoProveedor.Borrar(int.Parse(lblId.Text), conZupla))
                    {
                        lblError.Text = "Registro eliminado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }

                    List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla);
                    grvTiposProveedor.DataSource = _tiposProveedor;
                    grvTiposProveedor.DataBind();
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
        txtCodigoTipoProveedor.Text = "";
        txtDescripcion.Text = "";
        drpGrupoProveedor.SelectedIndex = 0;

        lblError.Text = "";
    }
}