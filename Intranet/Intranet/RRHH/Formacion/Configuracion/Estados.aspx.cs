using Datos;
using Datos.General;
using Datos.RRHH;
using Dominio.General;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_Formacion_Configuracion_Estados : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Estados de formación" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHFormacionConfiguracion.Substring(0, 1) == "1")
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
            new DataColumn("codigoDeEstado")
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
        if (_usuario != null && _usuario.RRHHFormacionConfiguracion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoDeEstado.Text != "")
        {
            rrhhFormacionEstado _formacionEstado = new rrhhFormacionEstado
            {
                CodigoDeEstado = txtCodigoDeEstado.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked,
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDeEstado.ToolTip != "")
                {
                    _formacionEstado.Id = int.Parse(txtCodigoDeEstado.ToolTip);

                    MetodosFormacionEstado.Actualizar(_formacionEstado, conZupla);
                }
                else
                {
                    MetodosFormacionEstado.Insertar(_formacionEstado, conZupla);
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

            rrhhFormacionEstado _formacionEstado = MetodosFormacionEstado.Buscar(_id, conZupla);

            txtCodigoDeEstado.Text = _formacionEstado.CodigoDeEstado;
            txtCodigoDeEstado.ToolTip = _formacionEstado.Id.ToString();
            chkActivo.Checked = _formacionEstado.Activo;
            txtDescripcion.Text = _formacionEstado.Descripcion;
        }

        foreach (GridViewRow _formacionEstado in grvEstados.Rows)
        {
            if (((LinkButton)_formacionEstado.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvEstados.SelectedIndex = _formacionEstado.RowIndex;
                break;
            }
        }
    }

    private void LimpiarControles()
    {
        txtCodigoDeEstado.Text = "";
        txtCodigoDeEstado.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        lblInfo.Text = "";
    }

    private void CargarFactores()
    {
        foreach (rrhhFormacionEstado _formacionEstado in MetodosFormacionEstado.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_formacionEstado.Id, _formacionEstado.CodigoDeEstado);
        }
        grvEstados.DataSource = _dt;
        grvEstados.DataBind();
    }
}