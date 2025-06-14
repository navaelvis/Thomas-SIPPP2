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

public partial class RRHH_Formacion_Empresas : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Empresas para formación" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHFormacion.Substring(0, 1) == "1")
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
            new DataColumn("codigoDeEmpresa")
        });

        if (!IsPostBack)
        {
            CargarEmpresas();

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
        if (_usuario != null && _usuario.RRHHFormacion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoDeEmpresa.Text != "")
        {
            rrhhEmpresa _factor = new rrhhEmpresa
            {
                CodigoDeEmpresa = txtCodigoDeEmpresa.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked,
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDeEmpresa.ToolTip != "")
                {
                    _factor.Id = int.Parse(txtCodigoDeEmpresa.ToolTip);

                    MetodosEmpresa.Actualizar(_factor, conZupla);

                }
                else
                {
                    MetodosEmpresa.Insertar(_factor, conZupla);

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
                CargarEmpresas();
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

            rrhhEmpresa _factor = MetodosEmpresa.Buscar(_id, conZupla);

            txtCodigoDeEmpresa.Text = _factor.CodigoDeEmpresa;
            txtCodigoDeEmpresa.ToolTip = _factor.Id.ToString();
            chkActivo.Checked = _factor.Activo;
            txtDescripcion.Text = _factor.Descripcion;
        }

        foreach (GridViewRow _factor in grvEmpresas.Rows)
        {
            if (((LinkButton)_factor.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvEmpresas.SelectedIndex = _factor.RowIndex;
                break;
            }
        }
    }

    private void LimpiarControles()
    {
        txtCodigoDeEmpresa.Text = "";
        txtCodigoDeEmpresa.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        lblInfo.Text = "";
    }

    private void CargarEmpresas()
    {
        foreach (rrhhEmpresa _factor in MetodosEmpresa.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_factor.Id, _factor.CodigoDeEmpresa);
        }
        grvEmpresas.DataSource = _dt;
        grvEmpresas.DataBind();
    }
}