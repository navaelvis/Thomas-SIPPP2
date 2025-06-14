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

public partial class RRHH_Formacion_Configuracion_Escala : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Escala de evaluación de formación" });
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
            new DataColumn("codigoDeEscala")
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

        if (txtCodigoDeEscala.Text != "")
        {
            rrhhFormacionEscala _formacionEscala = new rrhhFormacionEscala
            {
                CodigoDeEscala = txtCodigoDeEscala.Text,
                Descripcion = txtDescripcion.Text,
                Activa = chkActivo.Checked,
                Valor = decimal.Parse(txtValor.Text),
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDeEscala.ToolTip != "")
                {
                    _formacionEscala.Id = int.Parse(txtCodigoDeEscala.ToolTip);

                    MetodosFormacionEscala.Actualizar(_formacionEscala, conZupla);
                }
                else
                {
                    MetodosFormacionEscala.Insertar(_formacionEscala, conZupla);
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

            rrhhFormacionEscala _formacionEscala = MetodosFormacionEscala.Buscar(_id, conZupla);

            txtCodigoDeEscala.Text = _formacionEscala.CodigoDeEscala;
            txtCodigoDeEscala.ToolTip = _formacionEscala.Id.ToString();
            chkActivo.Checked = _formacionEscala.Activa;
            txtDescripcion.Text = _formacionEscala.Descripcion;
            txtValor.Text = _formacionEscala.Valor.ToString();
        }

        foreach (GridViewRow _formacionEscala in grvEscalas.Rows)
        {
            if (((LinkButton)_formacionEscala.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvEscalas.SelectedIndex = _formacionEscala.RowIndex;
                break;
            }
        }
    }

    private void LimpiarControles()
    {
        txtCodigoDeEscala.Text = "";
        txtCodigoDeEscala.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        lblInfo.Text = "";
    }

    private void CargarFactores()
    {
        foreach (rrhhFormacionEscala _formacionEscala in MetodosFormacionEscala.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_formacionEscala.Id, _formacionEscala.CodigoDeEscala);
        }
        grvEscalas.DataSource = _dt;
        grvEscalas.DataBind();
    }
}