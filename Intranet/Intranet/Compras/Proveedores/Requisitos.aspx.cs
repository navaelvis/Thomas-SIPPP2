using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Produccion;
using Dominio.Compras;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Proveedores_Requisitos : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de requisitos" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComRequisito.Substring(0, 1) == "1")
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

        List<comRequisito> _requisitos = MetodosRequisito.ObtenerTodos(conZupla);
        grvRequisitos.DataSource = _requisitos;
        grvRequisitos.DataBind();

        if (!Page.IsPostBack)
        {

        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        comRequisito _requisito = MetodosRequisito.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigoRequisito.Text = _requisito.NombreRequisito;
        txtDescripcion.Text = _requisito.Descripcion;

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvRequisitos.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvRequisitos.SelectedIndex = fila.RowIndex;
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
        if (_usuario != null && _usuario.ComRequisito.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoRequisito.Text != "")
        {
            try
            {
                comRequisito _requisito = new comRequisito
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    NombreRequisito = txtCodigoRequisito.Text,
                    Descripcion = txtDescripcion.Text,
                };
                if (_requisito.Id == 0)
                {
                    if (MetodosRequisito.Insertar(_requisito, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosRequisito.Actualizar(_requisito, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<comRequisito> _requisitos = MetodosRequisito.ObtenerTodos(conZupla);
                grvRequisitos.DataSource = _requisitos;
                grvRequisitos.DataBind();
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
        ////// verifica si tiene permisos para eliminar
        //genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        //if (_usuario != null && _usuario.Comrequisito.Substring(2, 1) != "1")
        //{
        //    lblError.Text = "No tiene permisos para realizar esta acción.";
        //    lblError.ForeColor = System.Drawing.Color.Red;
        //    return;
        //}

        //if (lblId.Text == "")
        //{
        //    lblError.Text = "Seleccione un registro para eliminar.";
        //    lblError.ForeColor = System.Drawing.Color.Red;
        //}
        //else
        //{
        //    try
        //    {
        //        if (MetodosRequisito.BuscarPorRequisito(int.Parse(lblId.Text), conZupla) == null)
        //        {
        //            if (MetodosRequisito.Borrar(int.Parse(lblId.Text), conZupla))
        //            {
        //                lblError.Text = "Registro eliminado con éxito.";
        //                lblError.ForeColor = System.Drawing.Color.Green;
        //            }

        //            List<comRequisito> _tiposProveedor = MetodosRequisito.ObtenerTodos(conZupla);
        //            grvTiposProveedor.DataSource = _tiposProveedor;
        //            grvTiposProveedor.DataBind();
        //        }
        //        else
        //        {
        //            lblError.Text = Recursos.ImposibleEliminar;
        //            lblError.ForeColor = System.Drawing.Color.Red;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        lblError.Text = ex.Message;
        //        lblError.ForeColor = System.Drawing.Color.Red;
        //    }
        //}
    }

    private void LimpiarFormulario()
    {
        lblId.Text = "";
        txtCodigoRequisito.Text = "";
        txtDescripcion.Text = "";

        lblError.Text = "";
    }
}