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

public partial class RRHH_Formacion_Tutores : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Tutores a evaluar" });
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
            new DataColumn("nombreDeTutor")
        });

        if (!IsPostBack)
        {
            CargarTutores();

            drpEmpresas.DataSource = MetodosEmpresa.ObtenerTodos(conZupla);
            drpEmpresas.DataTextField = "codigoDeEmpresa";
            drpEmpresas.DataValueField = "id";
            drpEmpresas.DataBind();
            drpEmpresas.Items.Insert(0, "...");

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

        if (txtNombreDeTutor.Text != "")
        {
            rrhhTutor _tutor = new rrhhTutor
            {
                NombreDeTutor = txtNombreDeTutor.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked,
                IdEmpresa = drpEmpresas.SelectedIndex > 0 ? int.Parse(drpEmpresas.SelectedValue) : (int?)null,
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtNombreDeTutor.ToolTip != "")
                {
                    _tutor.Id = int.Parse(txtNombreDeTutor.ToolTip);

                    MetodosTutor.Actualizar(_tutor, conZupla);

                }
                else
                {
                    MetodosTutor.Insertar(_tutor, conZupla);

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
                CargarTutores();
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

            rrhhTutor _tutor = MetodosTutor.Buscar(_id, conZupla);

            txtNombreDeTutor.Text = _tutor.NombreDeTutor;
            txtNombreDeTutor.ToolTip = _tutor.Id.ToString();
            chkActivo.Checked = _tutor.Activo;
            txtDescripcion.Text = _tutor.Descripcion;
            drpEmpresas.SelectedIndex = _tutor.IdEmpresa.HasValue ?
                drpEmpresas.Items.IndexOf(drpEmpresas.Items.FindByValue(_tutor.IdEmpresa.Value.ToString())) : 0;
        }

        foreach (GridViewRow _tutor in grvTutores.Rows)
        {
            if (((LinkButton)_tutor.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvTutores.SelectedIndex = _tutor.RowIndex;
                break;
            }
        }
    }

    private void LimpiarControles()
    {
        txtNombreDeTutor.Text = "";
        txtNombreDeTutor.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        drpEmpresas.SelectedIndex = 0;
        lblInfo.Text = "";
    }

    private void CargarTutores()
    {
        foreach (rrhhTutor _tutor in MetodosTutor.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_tutor.Id, _tutor.NombreDeTutor);
        }
        grvTutores.DataSource = _dt;
        grvTutores.DataBind();
    }
}