using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_ProductosTerminados_Estructura_Presentacion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Presentación" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvProductoTerminadoEstructura.Substring(0, 1) == "1")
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

        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("codigoDePresentacion")
        });

        if (!IsPostBack)
        {
            CargarPresentaciones();

            drpProducto.DataSource = MetodosProducto.ObtenerTodos(conZupla);
            drpProducto.DataTextField = "codigoProducto";
            drpProducto.DataValueField = "id";
            drpProducto.DataBind();
            drpProducto.Items.Insert(0, "Seleccione...");
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarControles();

        if (((LinkButton)sender).Text != "")
        {
            int _id = int.Parse(((LinkButton)sender).Text);

            proPresentacion _presentacion = MetodosPresentacion.Buscar(_id, conZupla);

            txtCodigoDePresentacion.Text = _presentacion.CodigoDePresentacion;
            txtCodigoDePresentacion.ToolTip = _presentacion.Id.ToString();
            //chkActivo.Checked = _presentacion.Activo;
            drpProducto.SelectedIndex = drpProducto.Items.IndexOf(drpProducto.Items.FindByValue(_presentacion.IdProducto.ToString()));
            drpProducto.BackColor = Color.White;
            txtDescripcion.Text = _presentacion.Descripcion;
        }

        foreach (GridViewRow _presentacion in grvPresentaciones.Rows)
        {
            if (((LinkButton)_presentacion.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvPresentaciones.SelectedIndex = _presentacion.RowIndex;
                break;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarControles();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.InvProductoTerminadoEstructura.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoDePresentacion.Text != "")
        {
            proPresentacion _nivel = new proPresentacion
            {
                CodigoDePresentacion = txtCodigoDePresentacion.Text,
                Descripcion = txtDescripcion.Text,
                //Activo = chkActivo.Checked,
                IdProducto = int.Parse(drpProducto.SelectedValue),
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDePresentacion.ToolTip != "")
                {
                    _nivel.Id = int.Parse(txtCodigoDePresentacion.ToolTip);

                    MetodosPresentacion.Actualizar(_nivel, conZupla);
                }
                else
                    MetodosPresentacion.Insertar(_nivel, conZupla);

                lblInfo.Text = "Registro actualizado con éxito.";
                lblInfo.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                lblInfo.Text = ex.Message;
                lblInfo.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                CargarPresentaciones();
            }
        }
    }

    //protected void btnCancelar_Click(object sender, EventArgs e)
    //{
    //    LimpiarControles();
    //}

    private void LimpiarControles()
    {
        grvPresentaciones.SelectedIndex = -1;

        txtCodigoDePresentacion.Text = "";
        txtCodigoDePresentacion.ToolTip = "";
        //chkActivo.Checked = false;
        txtDescripcion.Text = "";
        drpProducto.SelectedIndex = 0;
        drpProducto.BackColor = Color.Orange;
        lblInfo.Text = "";
    }

    protected void drpProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProducto.SelectedIndex > 0)
            drpProducto.BackColor = Color.White;
        else
            drpProducto.BackColor = Color.Orange;
    }

    private bool FormularioEsValido()
    {
        return txtCodigoDePresentacion.Text != "" &&
            drpProducto.SelectedIndex > 0;
    }

    private void CargarPresentaciones()
    {
        foreach (proPresentacion _nivel in MetodosPresentacion.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_nivel.Id, _nivel.CodigoDePresentacion);
        }
        grvPresentaciones.DataSource = _dt;
        grvPresentaciones.DataBind();
    }
}