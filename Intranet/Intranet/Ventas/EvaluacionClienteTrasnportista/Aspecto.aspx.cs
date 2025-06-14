using Datos;
using Datos.General;
using Datos.Ventas;
using Dominio.General;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_EvaluacionClienteTrasnportista_Aspecto : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo y Ventas";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Aspectos a evaluar" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.VenAspecto.Substring(0, 1) == "1")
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
            new DataColumn("codigoDeAspecto")
        });

        if (!IsPostBack)
        {
            CargarFactores();

            LimpiarControles();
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
        if (_usuario != null && _usuario.VenAspecto.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoDeAspecto.Text != "")
        {
            venAspecto _factor = new venAspecto
            {
                CodigoDeAspecto = txtCodigoDeAspecto.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked,
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDeAspecto.ToolTip != "")
                {
                    _factor.Id = int.Parse(txtCodigoDeAspecto.ToolTip);

                    MetodosAspecto.Actualizar(_factor, conZupla);
                }
                else
                {
                    MetodosAspecto.Insertar(_factor, conZupla);
                }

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
                CargarFactores();
            }
        }
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {

    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarControles();

        if (((LinkButton)sender).Text != "")
        {
            int _id = int.Parse(((LinkButton)sender).Text);

            venAspecto _factor = MetodosAspecto.Buscar(_id, conZupla);

            txtCodigoDeAspecto.Text = _factor.CodigoDeAspecto;
            txtCodigoDeAspecto.ToolTip = _factor.Id.ToString();
            chkActivo.Checked = _factor.Activo;
            txtDescripcion.Text = _factor.Descripcion;
        }

        foreach (GridViewRow _factor in grvAspectos.Rows)
        {
            if (((LinkButton)_factor.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvAspectos.SelectedIndex = _factor.RowIndex;
                break;
            }
        }
    }

    private void LimpiarControles()
    {
        txtCodigoDeAspecto.Text = "";
        txtCodigoDeAspecto.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        lblInfo.Text = "";
    }

    private void CargarFactores()
    {
        foreach (venAspecto _factor in MetodosAspecto.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_factor.Id, _factor.CodigoDeAspecto);
        }
        grvAspectos.DataSource = _dt;
        grvAspectos.DataBind();
    }
}