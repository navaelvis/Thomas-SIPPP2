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

public partial class RRHH_Formacion_Configuracion_Criterios : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Creterios de evaluación de formación" });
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
            new DataColumn("codigoDeCriterio")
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

        if (txtCodigoDeCriterio.Text != "")
        {
            rrhhFormacionCriterio _formacionCriterio = new rrhhFormacionCriterio
            {
                CodigoDeCriterio = txtCodigoDeCriterio.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked,
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDeCriterio.ToolTip != "")
                {
                    _formacionCriterio.Id = int.Parse(txtCodigoDeCriterio.ToolTip);

                    MetodosFormacionCriterio.Actualizar(_formacionCriterio, conZupla);
                }
                else
                {
                    MetodosFormacionCriterio.Insertar(_formacionCriterio, conZupla);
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

            rrhhFormacionCriterio _formacionCriterio = MetodosFormacionCriterio.Buscar(_id, conZupla);

            txtCodigoDeCriterio.Text = _formacionCriterio.CodigoDeCriterio;
            txtCodigoDeCriterio.ToolTip = _formacionCriterio.Id.ToString();
            chkActivo.Checked = _formacionCriterio.Activo;
            txtDescripcion.Text = _formacionCriterio.Descripcion;
        }

        foreach (GridViewRow _formacionCriterio in grvCriterios.Rows)
        {
            if (((LinkButton)_formacionCriterio.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvCriterios.SelectedIndex = _formacionCriterio.RowIndex;
                break;
            }
        }
    }

    private void LimpiarControles()
    {
        txtCodigoDeCriterio.Text = "";
        txtCodigoDeCriterio.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        lblInfo.Text = "";
    }

    private void CargarFactores()
    {
        foreach (rrhhFormacionCriterio _formacionCriterio in MetodosFormacionCriterio.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_formacionCriterio.Id, _formacionCriterio.CodigoDeCriterio);
        }
        grvCriterios.DataSource = _dt;
        grvCriterios.DataBind();
    }
}