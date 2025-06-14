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
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_MttoTrabajadores : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de trabajadores" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHTrabajador.Substring(0, 1) == "1")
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

        if (!Page.IsPostBack)
        {
            // obtiene la lista de trabajadores de la base de datos.
            DataTable dtTrabajadores = conZupla.ObtenerTrabajadores();
            DataView dvTrabajadores = new DataView(dtTrabajadores);
            //dvTrabajadores.Sort = "cedula asc";

            if (dtTrabajadores.Rows.Count > 0)
            {
                grvTrabajadores.DataSource = dvTrabajadores;
                grvTrabajadores.DataBind();
            }

            List<rrhhDepartamento> _departamentos = MetodosDepartamento.ObtenerTodos(conZupla);
            foreach (rrhhDepartamento departamento in _departamentos.OrderBy(dep => dep.Nombre))
            {
                drpDepartamentos.Items.Add(new ListItem { Text = departamento.Nombre, Value = departamento.Nombre.ToLower() });
                drpDepartamento.Items.Add(new ListItem { Text = departamento.Nombre, Value = departamento.Nombre.ToLower() });
            }
            drpDepartamento.Items.Insert(0, "Seleccione...");

            drpCargos.DataSource = MetodosCargo.ObtenerTodos(conZupla).OrderBy(car => car.CodigoDeCargo)
                .Select(car => new { id = car.CodigoDeCargo.ToLower(), codigoDeCargo = car.CodigoDeCargo });
            drpCargos.DataTextField = "codigoDeCargo";
            drpCargos.DataValueField = "id";
            drpCargos.DataBind();
            drpCargos.Items.Insert(0, "Seleccione...");
            drpCargos.BackColor = Color.Orange;
        }
    }

    protected void grvTrabajadores_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblInfo.Text = "";

        rrhhTrabajador _trabajador = MetodosTrabajador.Buscar(Int16.Parse(grvTrabajadores.Rows[grvTrabajadores.SelectedIndex].Cells[4].Text), conZupla);
        LlenarTextBoxEditar(_trabajador);

        if (grvTrabajadores.SelectedIndex > 0)
            grvTrabajadores.SelectedRow.Focus();
    }

    protected void drpDepartamentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblInfo.Text = "";

        if (drpDepartamentos.SelectedIndex > 0)
        {
            DataTable dtTrabajadores = conZupla.ObtenerTrabajadores();
            DataView dvTrabajadores = new DataView(dtTrabajadores);
            dvTrabajadores.RowFilter = "departamento = '" + drpDepartamentos.SelectedItem.Text + "'";

            if (dtTrabajadores.Rows.Count > 0)
            {
                grvTrabajadores.DataSource = dvTrabajadores;
                grvTrabajadores.DataBind();
            }
        }
        else if (drpDepartamentos.SelectedIndex == 0)
        {
            DataTable dtTrabajadores = conZupla.ObtenerTrabajadores();
            DataView dvTrabajadores = new DataView(dtTrabajadores);

            if (dtTrabajadores.Rows.Count > 0)
            {
                grvTrabajadores.DataSource = dvTrabajadores;
                grvTrabajadores.DataBind();
            }
        }

        LlenarTextBoxEditar(new rrhhTrabajador());
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        rrhhTrabajador _trabajador = conZupla.ObtenerTrabajador(grvTrabajadores.Rows[grvTrabajadores.SelectedIndex].Cells[3].Text);

        _trabajador.Codigo = txtCodigo.Text;
        _trabajador.Nombre = txtNombre.Text;
        _trabajador.Clase = txtClase.Text;
        _trabajador.Cargo = drpCargos.SelectedItem.Text;
        _trabajador.Departamento = drpDepartamento.SelectedItem.Text;
        _trabajador.Activo = chkActivo.Checked;
        _trabajador.FechaDesactivacion = txtFechaDeEgreso.Text != "" ? DateTime.Parse(txtFechaDeEgreso.Text) : (DateTime?)null;

        MetodosTrabajador.Actualizar(_trabajador, conZupla);

        lblInfo.Text = "Registro actualizado con éxito.";
        lblInfo.ForeColor = Color.Green;
    }

    private void LlenarTextBoxEditar(rrhhTrabajador pTrabajador)
    {
        chkActivo.Checked = pTrabajador.Activo;
        drpDepartamento.SelectedIndex = drpDepartamento.Items.IndexOf(drpDepartamento.Items.FindByValue(pTrabajador.Departamento.ToLower()));
        txtFechaDeEgreso.Text = pTrabajador.FechaDesactivacion.HasValue ? pTrabajador.FechaDesactivacion.Value.ToShortDateString() : "";
        txtCodigo.Text = pTrabajador.Codigo;
        txtCedula.Text = pTrabajador.Cedula;
        txtNombre.Text = pTrabajador.Nombre;
        txtClase.Text = pTrabajador.Clase;
        drpCargos.SelectedIndex = drpCargos.Items.IndexOf(drpCargos.Items.FindByValue(pTrabajador.Cargo.ToLower()));
    }

    protected void drpCargos_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpCargos.SelectedIndex > 0)
            drpCargos.BackColor = Color.White;
        else
            drpCargos.BackColor = Color.Orange;
    }

    protected void drpDepartamento_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpDepartamento.SelectedIndex > 0)
            drpDepartamento.BackColor = Color.White;
        else
            drpDepartamento.BackColor = Color.Orange;
    }

    protected void btnCodigo_Click(object sender, EventArgs e)
    {
        lblInfo.Text = "";

        int _linea = ((GridViewRow)((LinkButton)sender).Parent.Parent).RowIndex;

        rrhhTrabajador _trabajador = MetodosTrabajador.Buscar(Int16.Parse(grvTrabajadores.Rows[_linea].Cells[3].Text), conZupla);
        LlenarTextBoxEditar(_trabajador);

        grvTrabajadores.SelectedIndex = _linea;
        grvTrabajadores.SelectedRow.Focus();
    }
}