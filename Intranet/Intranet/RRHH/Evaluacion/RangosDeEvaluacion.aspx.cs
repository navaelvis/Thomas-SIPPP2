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

public partial class RRHH_Evaluacion_RangosDeEvaluacion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Rangos de evaluación" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHRango.Substring(0, 1) == "1")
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
            new DataColumn("codigoDeRango")
        });

        if (!IsPostBack)
        {
            CargarRangos();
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

            rrhhRangoDeEvaluacion _rango = new rrhhRangoDeEvaluacion
            {
                Id = txtCodigoDeRango.ToolTip != "" ? int.Parse(txtCodigoDeRango.ToolTip) : 0,
                CodigoDeRango = txtCodigoDeRango.Text,
                Activo = chkActivo.Checked,
                Descripcion = txtDescripcion.Text,
                DescripcionLarga = txtDescripcionLarga.Text,
                LimiteInferior = decimal.Parse(txtLimiteInferior.Text),
                LimiteSuperior = decimal.Parse(txtLimiteSuperior.Text),
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            if(_rango.EsValido)
            {
            try
            {
                if (_rango.Id > 0)
                {
                    _rango.Id = int.Parse(txtCodigoDeRango.ToolTip);

                    MetodosRangoDeEvaluacion.Actualizar(_rango, conZupla);
                }
                else
                    MetodosRangoDeEvaluacion.Insertar(_rango, conZupla);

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
                CargarRangos();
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

            rrhhRangoDeEvaluacion _rango = MetodosRangoDeEvaluacion.Buscar(_id, conZupla);

            txtCodigoDeRango.Text = _rango.CodigoDeRango;
            txtCodigoDeRango.ToolTip = _rango.Id.ToString();
            chkActivo.Checked = _rango.Activo;
            txtDescripcion.Text = _rango.Descripcion;
            txtDescripcionLarga.Text = _rango.DescripcionLarga;
            txtLimiteInferior.Text = _rango.LimiteInferior.ToString().Replace('.', ',');
            txtLimiteSuperior.Text = _rango.LimiteSuperior.ToString().Replace('.', ',');
        }

        foreach (GridViewRow _rango in grvRangos.Rows)
        {
            if (((LinkButton)_rango.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvRangos.SelectedIndex = _rango.RowIndex;
                break;
            }
        }
    }

    private void LimpiarControles()
    {
        txtCodigoDeRango.Text = "";
        txtCodigoDeRango.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        txtDescripcionLarga.Text = "";
        txtLimiteInferior.Text = "";
        txtLimiteSuperior.Text = "";
        lblInfo.Text = "";
    }

    private void CargarRangos()
    {
        foreach (rrhhRangoDeEvaluacion _rango in MetodosRangoDeEvaluacion.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_rango.Id, _rango.CodigoDeRango);
        }
        grvRangos.DataSource = _dt;
        grvRangos.DataBind();
    }
}