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

public partial class Inventario_ProductosTerminados_Estructura_Pasillo : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Pasillo" });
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
            new DataColumn("codigoDePasillo")
        });

        if (!IsPostBack)
        {
            CargarPasillos();

            drpAlmacen.DataSource = MetodosAlmacen.ObtenerTodos(conZupla);
            drpAlmacen.DataTextField = "codigoAlmacen";
            drpAlmacen.DataValueField = "id";
            drpAlmacen.DataBind();
            drpAlmacen.Items.Insert(0, "Seleccione...");
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarControles();

        if (((LinkButton)sender).Text != "")
        {
            int _id = int.Parse(((LinkButton)sender).Text);

            invPasillo _pasillo = MetodosPasillo.Buscar(_id, conZupla);

            txtCodigoDePasillo.Text = _pasillo.CodigoDePasillo;
            txtCodigoDePasillo.ToolTip = _pasillo.Id.ToString();
            chkActivo.Checked = _pasillo.Activo;
            drpAlmacen.SelectedIndex = drpAlmacen.Items.IndexOf(drpAlmacen.Items.FindByValue(_pasillo.IdAlmacen.ToString()));
            drpAlmacen.BackColor = Color.White;
            txtDescripcion.Text = _pasillo.Descripcion;
        }

        foreach (GridViewRow _pasillo in grvPasillos.Rows)
        {
            if (((LinkButton)_pasillo.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvPasillos.SelectedIndex = _pasillo.RowIndex;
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

        if (txtCodigoDePasillo.Text != "")
        {
            invPasillo _nivel = new invPasillo
            {
                CodigoDePasillo = txtCodigoDePasillo.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked,
                IdAlmacen = int.Parse(drpAlmacen.SelectedValue),
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDePasillo.ToolTip != "")
                {
                    _nivel.Id = int.Parse(txtCodigoDePasillo.ToolTip);

                    MetodosPasillo.Actualizar(_nivel, conZupla);
                }
                else
                    MetodosPasillo.Insertar(_nivel, conZupla);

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
                CargarPasillos();
            }
        }
    }

    //protected void btnCancelar_Click(object sender, EventArgs e)
    //{
    //    LimpiarControles();
    //}

    private void LimpiarControles()
    {
        grvPasillos.SelectedIndex = -1;

        txtCodigoDePasillo.Text = "";
        txtCodigoDePasillo.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        drpAlmacen.SelectedIndex = 0;
        drpAlmacen.BackColor = Color.Orange;
        lblInfo.Text = "";
    }

    protected void drpAlmacen_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpAlmacen.SelectedIndex > 0)
            drpAlmacen.BackColor = Color.White;
        else
            drpAlmacen.BackColor = Color.Orange;
    }

    private bool FormularioEsValido()
    {
        return txtCodigoDePasillo.Text != "" &&
            drpAlmacen.SelectedIndex > 0;
    }

    private void CargarPasillos()
    {
        foreach (invPasillo _nivel in MetodosPasillo.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_nivel.Id, _nivel.CodigoDePasillo);
        }
        grvPasillos.DataSource = _dt;
        grvPasillos.DataBind();
    }
}