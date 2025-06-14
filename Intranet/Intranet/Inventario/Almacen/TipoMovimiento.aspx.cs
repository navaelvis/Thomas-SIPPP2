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
using Transversal.Enums;

public partial class Inventario_Movimiento_TipoMovimiento : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de tipos de movimiento" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvTipoMovimiento.Substring(0, 1) == "1")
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

        List<invTipoMovimiento> _tipoMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);
        grvTipoMovimientos.DataSource = _tipoMovimientos;
        grvTipoMovimientos.DataBind();

        if (!Page.IsPostBack)
        {

        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        invTipoMovimiento _tipoMovimiento = MetodosTipoMovimiento.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigoTipoMovimiento.Text = _tipoMovimiento.CodigoTipoMovimiento;
        txtDescripcion.Text = _tipoMovimiento.Descripcion;
        radEntradaSalida.SelectedIndex = _tipoMovimiento.EntradaSalida ? 0 : 1;

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvTipoMovimientos.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvTipoMovimientos.SelectedIndex = fila.RowIndex;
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
        if (_usuario != null && _usuario.InvTipoMovimiento.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoTipoMovimiento.Text != "")
        {
            try
            {
                invTipoMovimiento _tipoMovimiento = new invTipoMovimiento
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoTipoMovimiento = txtCodigoTipoMovimiento.Text,
                    Descripcion = txtDescripcion.Text,
                    EntradaSalida = radEntradaSalida.SelectedValue == "1" ? true : false,
                    Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                };
                if (_tipoMovimiento.Id == 0)
                {
                    if (MetodosTipoMovimiento.Insertar(_tipoMovimiento, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosTipoMovimiento.Actualizar(_tipoMovimiento, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<invTipoMovimiento> _tipoMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);
                grvTipoMovimientos.DataSource = _tipoMovimientos;
                grvTipoMovimientos.DataBind();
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
        //if (_usuario != null && _usuario.InvTipoMovimiento.Substring(2, 1) != "1")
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
        txtCodigoTipoMovimiento.Text = "";
        txtDescripcion.Text = "";
        radEntradaSalida.SelectedIndex = -1;

        lblError.Text = "";
    }
}