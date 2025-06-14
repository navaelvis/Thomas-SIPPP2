using Datos;
using Datos.General;
using Datos.Inventario;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_ProductosTerminados_Estructura_Posicion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Posición" });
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
            new DataColumn("codigoDePosicion")
        });

        if (!IsPostBack)
        {
            CargarPosiciones();

            //drpAlmacen.DataSource = MetodosAlmacen.ObtenerTodos(conZupla);
            //drpAlmacen.DataTextField = "codigoAlmacen";
            //drpAlmacen.DataValueField = "id";
            //drpAlmacen.DataBind();
            //drpAlmacen.Items.Insert(0, "Seleccione...");
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarControles();

        if (((LinkButton)sender).Text != "")
        {
            int _id = int.Parse(((LinkButton)sender).Text);

            invPosicion _nivel = MetodosPosicion.Buscar(_id, conZupla);

            txtCodigoDePosicion.Text = _nivel.CodigoDePosicion;
            txtCodigoDePosicion.ToolTip = _nivel.Id.ToString();
            //chkActivo.Checked = _nivel.Activo;
            //drpAlmacen.SelectedIndex = drpAlmacen.Items.IndexOf(drpAlmacen.Items.FindByValue(_nivel.IdAlmacen.ToString()));
            //drpAlmacen.BackColor = Color.White;
            txtDescripcion.Text = _nivel.Descripcion;
        }

        foreach (GridViewRow _nivel in grvPosiciones.Rows)
        {
            if (((LinkButton)_nivel.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvPosiciones.SelectedIndex = _nivel.RowIndex;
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

        if (txtCodigoDePosicion.Text != "")
        {
            invPosicion _nivel = new invPosicion
            {
                CodigoDePosicion = txtCodigoDePosicion.Text,
                Descripcion = txtDescripcion.Text,
                //Activo = chkActivo.Checked,
                //IdAlmacen = int.Parse(drpAlmacen.SelectedValue),
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDePosicion.ToolTip != "")
                {
                    _nivel.Id = int.Parse(txtCodigoDePosicion.ToolTip);

                    MetodosPosicion.Actualizar(_nivel, conZupla);
                }
                else
                    MetodosPosicion.Insertar(_nivel, conZupla);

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
                CargarPosiciones();
            }
        }
    }

    //protected void btnCancelar_Click(object sender, EventArgs e)
    //{
    //    LimpiarControles();
    //}

    private void LimpiarControles()
    {
        grvPosiciones.SelectedIndex = -1;

        txtCodigoDePosicion.Text = "";
        txtCodigoDePosicion.ToolTip = "";
        txtDescripcion.Text = "";
        //chkActivo.Checked = false;
        //drpAlmacen.SelectedIndex = 0;
        //drpAlmacen.BackColor = Color.Orange;
        lblInfo.Text = "";
    }

    //protected void drpAlmacen_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (drpAlmacen.SelectedIndex > 0)
    //        drpAlmacen.BackColor = Color.White;
    //    else
    //        drpAlmacen.BackColor = Color.Orange;
    //}

    private bool FormularioEsValido()
    {
        return txtCodigoDePosicion.Text != "";
    }

    private void CargarPosiciones()
    {
        foreach (invPosicion _nivel in MetodosPosicion.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_nivel.Id, _nivel.CodigoDePosicion);
        }
        grvPosiciones.DataSource = _dt;
        grvPosiciones.DataBind();
    }
}