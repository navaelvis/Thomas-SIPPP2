using Datos;
using Datos.General;
using Datos.RRHH;
using Dominio.General;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_Estructura_Cargo : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Cargos" });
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
            new DataColumn("codigoDeCargo")
        });

        if (!IsPostBack)
        {
            CargarCargos();

            LimpiarControles();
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

        if (txtCodigoDeCargo.Text != "")
        {
            rrhhCargo _cargo = new rrhhCargo
            {
                CodigoDeCargo = txtCodigoDeCargo.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked,
                IdNivel = int.Parse(lstCargoNiveles.Items[0].Value),
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDeCargo.ToolTip != "")
                {
                    _cargo.Id = int.Parse(txtCodigoDeCargo.ToolTip);

                    MetodosCargo.Actualizar(_cargo, conZupla);
                }
                else
                    MetodosCargo.Insertar(_cargo, conZupla);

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
                CargarCargos();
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

            rrhhCargo _cargo = MetodosCargo.Buscar(_id, conZupla);

            txtCodigoDeCargo.Text = _cargo.CodigoDeCargo;
            txtCodigoDeCargo.ToolTip = _cargo.Id.ToString();
            chkActivo.Checked = _cargo.Activo;
            txtDescripcion.Text = _cargo.Descripcion;

            ListItem _nivel = lstNiveles.Items.FindByValue(_cargo.IdNivel.ToString());

            lstNiveles.Items.Remove(_nivel);
            lstCargoNiveles.Items.Add(_nivel);

            lstNiveles.SelectedIndex = -1;
            lstCargoNiveles.SelectedIndex = -1;

            if (lstCargoNiveles.Items.Count > 0)
                lstCargoNiveles.BackColor = Color.White;
            else
                lstCargoNiveles.BackColor = Color.Orange;
        }

        foreach (GridViewRow _cargo in grvCargos.Rows)
        {
            if (((LinkButton)_cargo.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvCargos.SelectedIndex = _cargo.RowIndex;
                break;
            }
        }
    }

    private void LimpiarControles()
    {
        txtCodigoDeCargo.Text = "";
        txtCodigoDeCargo.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        lblInfo.Text = "";

        List<rrhhNivel> _niveles = MetodosNivel.ObtenerTodos(conZupla);
        lstNiveles.DataSource = _niveles;
        lstNiveles.DataTextField = "codigoDeNivel";
        lstNiveles.DataValueField = "id";
        lstNiveles.DataBind();

        lstCargoNiveles.Items.Clear();
        lstCargoNiveles.BackColor = Color.Orange;

        grvCargos.SelectedIndex = -1;
    }

    private void CargarCargos()
    {
        foreach (rrhhCargo _cargo in MetodosCargo.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_cargo.Id, _cargo.CodigoDeCargo);
        }
        grvCargos.DataSource = _dt;
        grvCargos.DataBind();
    }

    protected void lstNiveles_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstNiveles.SelectedIndex == -1)
            return;
        if (lstCargoNiveles.Items.Count > 0)
            return;

        lstCargoNiveles.Items.Add(lstNiveles.SelectedItem);
        lstNiveles.Items.Remove(lstNiveles.SelectedItem);
        lstNiveles.SelectedIndex = -1;
        lstCargoNiveles.SelectedIndex = -1;

        if (lstCargoNiveles.Items.Count > 0)
            lstCargoNiveles.BackColor = Color.White;
        else
            lstCargoNiveles.BackColor = Color.Orange;

    }

    protected void lstCargoNiveles_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstCargoNiveles.SelectedIndex == -1)
            return;

        lstNiveles.Items.Add(lstCargoNiveles.SelectedItem);
        lstCargoNiveles.Items.Remove(lstCargoNiveles.SelectedItem);
        lstCargoNiveles.SelectedIndex = -1;
        lstNiveles.SelectedIndex = -1;

        if (lstCargoNiveles.Items.Count > 0)
            lstCargoNiveles.BackColor = Color.White;
        else
            lstCargoNiveles.BackColor = Color.Orange;
    }
}