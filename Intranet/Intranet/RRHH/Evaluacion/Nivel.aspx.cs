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

public partial class RRHH_Evaluacion_Nivel : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Niveles de evaluación" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHNivel.Substring(0, 1) == "1")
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
            new DataColumn("codigoDeNivel")
        });

        if (!IsPostBack)
        {
            CargarNiveles();
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarControles();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        ////// verifica si tiene permisos para Guardar
        //genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        //if (_usuario != null && _usuario.ProProducto.Substring(1, 1) != "1")
        //{
        //    lblError.Text = "No tiene permisos para realizar esta acción.";
        //    lblError.ForeColor = System.Drawing.Color.Red;
        //    return;
        //}

        if (txtCodigoDeNivel.Text != "")
        {
            rrhhNivel _nivel = new rrhhNivel
            {
                CodigoDeNivel = txtCodigoDeNivel.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked,
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDeNivel.ToolTip != "")
                {
                    _nivel.Id = int.Parse(txtCodigoDeNivel.ToolTip);

                    MetodosNivel.Actualizar(_nivel, conZupla);
                }
                else
                    MetodosNivel.Insertar(_nivel, conZupla);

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
                CargarNiveles();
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

            rrhhNivel _nivel = MetodosNivel.Buscar(_id, conZupla);

            txtCodigoDeNivel.Text = _nivel.CodigoDeNivel;
            txtCodigoDeNivel.ToolTip = _nivel.Id.ToString();
            chkActivo.Checked = _nivel.Activo;
            txtDescripcion.Text = _nivel.Descripcion;
        }

        foreach (GridViewRow _nivel in grvNiveles.Rows)
        {
            if (((LinkButton)_nivel.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvNiveles.SelectedIndex = _nivel.RowIndex;
                break;
            }
        }
    }

    private void LimpiarControles()
    {
        txtCodigoDeNivel.Text = "";
        txtCodigoDeNivel.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        lblInfo.Text = "";
    }

    private void CargarNiveles()
    {
        foreach (rrhhNivel _nivel in MetodosNivel.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_nivel.Id, _nivel.CodigoDeNivel);
        }
        grvNiveles.DataSource = _dt;
        grvNiveles.DataBind();
    }
}