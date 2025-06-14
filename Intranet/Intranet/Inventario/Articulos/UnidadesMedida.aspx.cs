using Datos;
using Datos.General;
using Datos.Inventario;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Inventario_Articulos_UnidadesMedida : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de tipos de proveedor" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvUnidadMedida.Substring(0, 1) == "1")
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

        List<invUnidadMedida> _unidadesMedida = MetodosUnidadMedida.ObtenerTodos(conZupla);
        grvUnidadesMedida.DataSource = _unidadesMedida;
        grvUnidadesMedida.DataBind();

        if (!Page.IsPostBack)
        {

        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        invUnidadMedida _tipoProveedor = MetodosUnidadMedida.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigoUnidadMedida.Text = _tipoProveedor.CodigoUnidadMedida;
        txtDescripcion.Text = _tipoProveedor.Descripcion;

        lblInfo.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvUnidadesMedida.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvUnidadesMedida.SelectedIndex = fila.RowIndex;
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
        if (_usuario != null && _usuario.InvUnidadMedida.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoUnidadMedida.Text != "")
        {
            try
            {
                invUnidadMedida _tipoProveedor = new invUnidadMedida
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoUnidadMedida = txtCodigoUnidadMedida.Text,
                    Descripcion = txtDescripcion.Text,
                };
                if (_tipoProveedor.Id == 0)
                {
                    if (MetodosUnidadMedida.Insertar(_tipoProveedor, conZupla))
                    {
                        lblInfo.Text = "Registro ingresado con éxito.";
                        lblInfo.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosUnidadMedida.Actualizar(_tipoProveedor, conZupla))
                    {
                        lblInfo.Text = "Registro actualizado con éxito.";
                        lblInfo.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<invUnidadMedida> _unidadesMedida = MetodosUnidadMedida.ObtenerTodos(conZupla);
                grvUnidadesMedida.DataSource = _unidadesMedida;
                grvUnidadesMedida.DataBind();
            }
            catch (Exception ex)
            {
                lblInfo.Text = ex.Message;
                lblInfo.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.InvUnidadMedida.Substring(2, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (lblId.Text == "")
        {
            lblInfo.Text = "Seleccione un registro para eliminar.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
        }
        else
        {
            try
            {
                if (MetodosArticulo.BuscarPorUnidadMedida(int.Parse(lblId.Text), conZupla) == null)
                {
                    if (MetodosUnidadMedida.Borrar(int.Parse(lblId.Text), conZupla))
                    {
                        lblInfo.Text = "Registro eliminado con éxito.";
                        lblInfo.ForeColor = System.Drawing.Color.Green;
                    }

                    List<invUnidadMedida> _tiposProveedor = MetodosUnidadMedida.ObtenerTodos(conZupla);
                    grvUnidadesMedida.DataSource = _tiposProveedor;
                    grvUnidadesMedida.DataBind();
                }
                else
                {
                    lblInfo.Text = Recursos.ImposibleEliminar;
                    lblInfo.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblInfo.Text = ex.Message;
                lblInfo.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    private void LimpiarFormulario()
    {
        lblId.Text = "";
        txtCodigoUnidadMedida.Text = "";
        txtDescripcion.Text = "";

        lblInfo.Text = "";
    }
}