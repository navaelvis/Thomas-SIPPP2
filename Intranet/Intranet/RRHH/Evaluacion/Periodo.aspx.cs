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

public partial class RRHH_Evaluacion_Periodo : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Períodos a evaluar" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHPeriodo.Substring(0, 1) == "1")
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
            new DataColumn("codigoDePeriodo")
        });

        if (!IsPostBack)
        {
            CargarPeriodos();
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

        if (txtCodigoDePeriodo.Text != "")
        {
            rrhhPeriodo _periodo = new rrhhPeriodo
            {
                CodigoDePeriodo = txtCodigoDePeriodo.Text,
                Activo = chkActivo.Checked,
                Desde = txtDesde.Text.IndexOf("-") == 3 ? txtDesde.Text : txtDesde.Text.Replace("-", "").Insert(3 , "-"),
                Hasta = txtHasta.Text.IndexOf("-") == 3 ? txtHasta.Text : txtHasta.Text.Replace("-", "").Insert(3, "-"),
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDePeriodo.ToolTip != "")
                {
                    _periodo.Id = int.Parse(txtCodigoDePeriodo.ToolTip);

                    MetodosPeriodo.Actualizar(_periodo, conZupla);
                }
                else
                    MetodosPeriodo.Insertar(_periodo, conZupla);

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
                CargarPeriodos();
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

            rrhhPeriodo _periodo = MetodosPeriodo.Buscar(_id, conZupla);

            txtCodigoDePeriodo.Text = _periodo.CodigoDePeriodo;
            txtCodigoDePeriodo.ToolTip = _periodo.Id.ToString();
            chkActivo.Checked = _periodo.Activo;
            txtDesde.Text = _periodo.Desde;
            txtHasta.Text = _periodo.Hasta;
        }

        foreach (GridViewRow _periodo in grvPeriodos.Rows)
        {
            if (((LinkButton)_periodo.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvPeriodos.SelectedIndex = _periodo.RowIndex;
                break;
            }
        }
    }

    private void LimpiarControles()
    {
        txtCodigoDePeriodo.Text = "";
        chkActivo.Checked = false;
        txtDesde.Text = "";
        txtHasta.Text = "";
        lblInfo.Text = "";
    }

    private void CargarPeriodos()
    {
        foreach (rrhhPeriodo _periodo in MetodosPeriodo.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_periodo.Id, _periodo.CodigoDePeriodo);
        }
        grvPeriodos.DataSource = _dt;
        grvPeriodos.DataBind();
    }
}