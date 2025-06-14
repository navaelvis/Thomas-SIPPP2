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

public partial class RRHH_Evaluacion_Factor : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Factores a evaluar" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHFactor.Substring(0, 1) == "1")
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
            new DataColumn("codigoDeFactor")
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
        if (_usuario != null && _usuario.RRHHFactor.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoDeFactor.Text != "")
        {
            rrhhFactor _factor = new rrhhFactor
            {
                CodigoDeFactor = txtCodigoDeFactor.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked,
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDeFactor.ToolTip != "")
                {
                    _factor.Id = int.Parse(txtCodigoDeFactor.ToolTip);

                    MetodosFactor.Actualizar(_factor, conZupla);

                    MetodosFactorNivel.BorrarPorFactor(_factor.Id, conZupla);
                    foreach (ListItem _item in lstFactorNiveles.Items)
                    {
                        MetodosFactorNivel.Insertar(new rrhhFactorNivel { IdFactor = _factor.Id, IdNivel = Int16.Parse(_item.Value) }, conZupla);
                    }
                }
                else
                {
                    MetodosFactor.Insertar(_factor, conZupla);

                    _factor = MetodosFactor.ObtenerTodos(conZupla).Last();
                    foreach (ListItem _item in lstFactorNiveles.Items)
                    {
                        MetodosFactorNivel.Insertar(new rrhhFactorNivel { IdFactor = _factor.Id, IdNivel = Int16.Parse(_item.Value) }, conZupla);
                    }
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

            rrhhFactor _factor = MetodosFactor.Buscar(_id, conZupla);

            txtCodigoDeFactor.Text = _factor.CodigoDeFactor;
            txtCodigoDeFactor.ToolTip = _factor.Id.ToString();
            chkActivo.Checked = _factor.Activo;
            txtDescripcion.Text = _factor.Descripcion;

            List<rrhhFactorNivel> _factorNiveles = MetodosFactorNivel.BuscarPorFactor(_id, conZupla);

            foreach (rrhhFactorNivel _item in _factorNiveles)
            {
                ListItem _nivel = lstNiveles.Items.FindByValue(_item.IdNivel.ToString());

                lstNiveles.Items.Remove(_nivel);
                lstFactorNiveles.Items.Add(_nivel);

                lstNiveles.SelectedIndex = -1;
                lstFactorNiveles.SelectedIndex = -1;
            }
        }

        foreach (GridViewRow _factor in grvFactores.Rows)
        {
            if (((LinkButton)_factor.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvFactores.SelectedIndex = _factor.RowIndex;
                break;
            }
        }
    }

    private void LimpiarControles()
    {
        txtCodigoDeFactor.Text = "";
        txtCodigoDeFactor.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        lblInfo.Text = "";

        List<rrhhNivel> _niveles = MetodosNivel.ObtenerTodos(conZupla);
        lstNiveles.DataSource = _niveles;
        lstNiveles.DataTextField = "codigoDeNivel";
        lstNiveles.DataValueField = "id";
        lstNiveles.DataBind();

        lstFactorNiveles.Items.Clear();
    }

    private void CargarFactores()
    {
        foreach (rrhhFactor _factor in MetodosFactor.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_factor.Id, _factor.CodigoDeFactor);
        }
        grvFactores.DataSource = _dt;
        grvFactores.DataBind();
    }

    protected void lstNiveles_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(lstNiveles.SelectedIndex == -1)
            return;

        lstFactorNiveles.Items.Add(lstNiveles.SelectedItem);
        lstNiveles.Items.Remove(lstNiveles.SelectedItem);
        lstNiveles.SelectedIndex = -1;
        lstFactorNiveles.SelectedIndex = -1;
    }

    protected void lstFactorNiveles_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstFactorNiveles.SelectedIndex == -1)
            return;

        lstNiveles.Items.Add(lstFactorNiveles.SelectedItem);
        lstFactorNiveles.Items.Remove(lstFactorNiveles.SelectedItem);
        lstFactorNiveles.SelectedIndex = -1;
        lstNiveles.SelectedIndex = -1;
    }
}