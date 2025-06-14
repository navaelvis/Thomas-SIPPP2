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

public partial class Inventario_ProductosTerminados_Estructura_Estibado : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Estibado" });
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
            new DataColumn("codigoDeEstibado")
        });

        if (!IsPostBack)
        {
            CargarEstibados();

            drpProducto.DataSource = MetodosProducto.ObtenerTodos(conZupla);
            drpProducto.DataTextField = "codigoProducto";
            drpProducto.DataValueField = "id";
            drpProducto.DataBind();
            drpProducto.Items.Insert(0, "Seleccione...");

            drpPresentacion.DataSource = MetodosPresentacion.ObtenerTodos(conZupla);
            drpPresentacion.DataTextField = "codigoDePresentacion";
            drpPresentacion.DataValueField = "id";
            drpPresentacion.DataBind();
            if(drpPresentacion.Items.Count > 0) drpPresentacion.Items.Insert(0, "Seleccione...");
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarControles();

        if (((LinkButton)sender).Text != "")
        {
            int _id = int.Parse(((LinkButton)sender).Text);

            invEstibado _estibado = MetodosEstibado.Buscar(_id, conZupla);

            txtCodigoDeEstibado.Text = _estibado.CodigoDeEstibado;
            txtCodigoDeEstibado.ToolTip = _estibado.Id.ToString();
            //chkActivo.Checked = _estibado.Activo;
            drpProducto.SelectedIndex = drpProducto.Items.IndexOf(drpProducto.Items.FindByValue(_estibado.IdProducto.ToString()));
            drpProducto.BackColor = Color.White;
            if (_estibado.IdPresentacion.HasValue) drpPresentacion.SelectedIndex = drpPresentacion.Items.IndexOf(drpPresentacion.Items.FindByValue(_estibado.IdPresentacion.Value.ToString()));
            txtDescripcion.Text = _estibado.Descripcion;
            txtCajasPorEstiba.Text = _estibado.CajasPorEstiba.ToString();
        }

        foreach (GridViewRow _estibado in grvEstibados.Rows)
        {
            if (((LinkButton)_estibado.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvEstibados.SelectedIndex = _estibado.RowIndex;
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

        if (txtCodigoDeEstibado.Text != "")
        {
            invEstibado _nivel = new invEstibado
            {
                CodigoDeEstibado = txtCodigoDeEstibado.Text,
                Descripcion = txtDescripcion.Text,
                //Activo = chkActivo.Checked,
                IdProducto = int.Parse(drpProducto.SelectedValue),
                IdPresentacion = drpPresentacion.SelectedIndex > 0 ? int.Parse(drpPresentacion.SelectedValue) : (int?)null,
                CajasPorEstiba = int.Parse(txtCajasPorEstiba.Text),
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDeEstibado.ToolTip != "")
                {
                    _nivel.Id = int.Parse(txtCodigoDeEstibado.ToolTip);

                    MetodosEstibado.Actualizar(_nivel, conZupla);
                }
                else
                    MetodosEstibado.Insertar(_nivel, conZupla);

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
                CargarEstibados();
            }
        }
    }

    //protected void btnCancelar_Click(object sender, EventArgs e)
    //{
    //    LimpiarControles();
    //}

    private void LimpiarControles()
    {
        grvEstibados.SelectedIndex = -1;

        txtCodigoDeEstibado.Text = "";
        txtCodigoDeEstibado.ToolTip = "";
        //chkActivo.Checked = false;
        txtDescripcion.Text = "";
        drpProducto.SelectedIndex = 0;
        drpProducto.BackColor = Color.Orange;
        drpPresentacion.Items.Clear();
        txtCajasPorEstiba.Text = "";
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
        return txtCodigoDeEstibado.Text != "" &&
            drpProducto.SelectedIndex > 0 &&
            txtCajasPorEstiba.Text != "";
    }

    private void CargarEstibados()
    {
        foreach (invEstibado _nivel in MetodosEstibado.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_nivel.Id, _nivel.CodigoDeEstibado);
        }
        grvEstibados.DataSource = _dt;
        grvEstibados.DataBind();
    }
}