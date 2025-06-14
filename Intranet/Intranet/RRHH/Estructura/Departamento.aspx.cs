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

public partial class RRHH_Departamento : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Departamentos" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHCargo.Substring(0, 1) == "1")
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
            new DataColumn("codigoDeDepartamento")
        });

        if (!IsPostBack)
        {
            CargarDepartamentos();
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

        if (txtCodigoDeDepartamento.Text != "")
        {
            rrhhDepartamento _departamento = new rrhhDepartamento
            {
                Nombre = txtCodigoDeDepartamento.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked,
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDeDepartamento.ToolTip != "")
                {
                    _departamento.Id = int.Parse(txtCodigoDeDepartamento.ToolTip);

                    MetodosDepartamento.Actualizar(_departamento, conZupla);
                }
                else
                    MetodosDepartamento.Insertar(_departamento, conZupla);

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
                CargarDepartamentos();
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

            rrhhDepartamento _departamento = MetodosDepartamento.Buscar(_id, conZupla);

            txtCodigoDeDepartamento.Text = _departamento.Nombre;
            txtCodigoDeDepartamento.ToolTip = _departamento.Id.ToString();
            chkActivo.Checked = _departamento.Activo;
            txtDescripcion.Text = _departamento.Descripcion;
        }

        foreach (GridViewRow _departamento in grvDepartamentos.Rows)
        {
            if (((LinkButton)_departamento.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvDepartamentos.SelectedIndex = _departamento.RowIndex;
                break;
            }
        }
    }

    private void LimpiarControles()
    {
        txtCodigoDeDepartamento.Text = "";
        txtCodigoDeDepartamento.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        lblInfo.Text = "";
    }

    private void CargarDepartamentos()
    {
        foreach (rrhhDepartamento _departamento in MetodosDepartamento.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_departamento.Id, _departamento.Nombre);
        }
        grvDepartamentos.DataSource = _dt;
        grvDepartamentos.DataBind();
    }
}